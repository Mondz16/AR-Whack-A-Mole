using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Readers;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class BoardPlacementController : MonoBehaviour
{
    [SerializeField] private ARRaycastManager raycastManager;
	[SerializeField] private ARAnchorManager anchorManager;
	[SerializeField] private ARPlaneManager planeManager;
	[SerializeField] private GameObject boardPrefab;
	[SerializeField] private bool placeOnce = true;
	[SerializeField] private bool logDebug = false; // default off for performance

	[Header("Placement UI")]
	[SerializeField] private GameObject placementUIPanel;
	[SerializeField] private TMP_Text scanningText;
	[SerializeField] private TMP_Text placementInstructionText;
	[SerializeField] private string scanningMessage = "Scanning area...";
	[SerializeField] private string placementReadyMessage = "Touch the highlighted area to place the board";

	// XR Interactor-driven spawn (mirrors ARInteractorSpawnTrigger)
	[SerializeField] private XRRayInteractor arInteractor;
	[SerializeField] private bool requireHorizontalUpSurface = false;
	public enum SpawnTriggerType { SelectAttempt, InputAction }
	[SerializeField] private SpawnTriggerType spawnTriggerType = SpawnTriggerType.SelectAttempt;
	[SerializeField] private XRInputButtonReader spawnObjectInput = new XRInputButtonReader("Spawn Object");
	[SerializeField] private bool blockSpawnWhenInteractorHasSelection = true;

	private static readonly List<ARRaycastHit> RaycastHits = new List<ARRaycastHit>();
	private ARAnchor placedAnchor;
	private GameObject placedBoard;
	private EventSystem _cachedEventSystem;

	private bool attemptSpawn;
	private bool everHadSelection;
	private bool hasValidPlacementTarget = false;

	private void Awake()
	{
		if (raycastManager == null) raycastManager = GetComponent<ARRaycastManager>();
		if (anchorManager == null) anchorManager = GetComponent<ARAnchorManager>();
		if (planeManager == null) planeManager = GetComponent<ARPlaneManager>();

		if (logDebug)
		{
			Debug.Log($"BoardPlacementController.Awake: raycast={(raycastManager!=null)}, anchor={(anchorManager!=null)}, plane={(planeManager!=null)}");
		}
	}

	private void Start()
	{
		UpdatePlacementUI();
	}

	private void OnEnable()
	{
		spawnObjectInput.EnableDirectActionIfModeUsed();
	}

	private void OnDisable()
	{
		spawnObjectInput.DisableDirectActionIfModeUsed();
	}

	private void Update()
	{
		if (placeOnce && placedBoard != null)
		{
			if (placementUIPanel != null && placementUIPanel.activeSelf)
				placementUIPanel.SetActive(false);
			return;
		}

		bool previousHasValidTarget = hasValidPlacementTarget;
		hasValidPlacementTarget = false;

		// If an XR Ray Interactor is provided, use its trigger logic similar to ARInteractorSpawnTrigger
		if (arInteractor != null)
		{
			// Check if we have a valid placement target
			if (arInteractor.TryGetCurrentARRaycastHit(out var arRaycastHit))
			{
				var plane = planeManager != null ? planeManager.GetPlane(arRaycastHit.trackableId) : null;
				if (plane != null)
				{
					if (!requireHorizontalUpSurface || plane.alignment == PlaneAlignment.HorizontalUp)
					{
						hasValidPlacementTarget = true;
					}
				}
			}

			// Handle deferred spawn attempt
			if (attemptSpawn)
			{
				attemptSpawn = false;

				// Cancel if interactor ended up selecting something
				if (arInteractor.hasSelection)
					return;

				if (_cachedEventSystem == null) _cachedEventSystem = EventSystem.current;
				bool isPointerOverUI = _cachedEventSystem != null && _cachedEventSystem.IsPointerOverGameObject(-1);
				if (!isPointerOverUI && arInteractor.TryGetCurrentARRaycastHit(out var arRaycastHit2))
				{
					// Validate plane and alignment if requested
					var plane = planeManager != null ? planeManager.GetPlane(arRaycastHit2.trackableId) : null;
					if (plane == null)
						return;
					if (requireHorizontalUpSurface && plane.alignment != PlaneAlignment.HorizontalUp)
						return;

					PlaceUsingARRaycastHit(arRaycastHit2);
				}

				return;
			}

			var selectState = arInteractor.logicalSelectState;
			if (blockSpawnWhenInteractorHasSelection)
			{
				if (selectState.wasPerformedThisFrame)
					everHadSelection = arInteractor.hasSelection;
				else if (selectState.active)
					everHadSelection |= arInteractor.hasSelection;
			}

			attemptSpawn = false;
			switch (spawnTriggerType)
			{
				case SpawnTriggerType.SelectAttempt:
					if (selectState.wasCompletedThisFrame)
						attemptSpawn = !arInteractor.hasSelection && !everHadSelection;
					break;
				case SpawnTriggerType.InputAction:
					if (spawnObjectInput.ReadWasPerformedThisFrame())
						attemptSpawn = !arInteractor.hasSelection && !everHadSelection;
					break;
			}

			// Update UI if state changed
			if (previousHasValidTarget != hasValidPlacementTarget)
			{
				UpdatePlacementUI();
			}

			return;
		}

		// Fallback: original touch-to-place behavior
		// Check for valid placement target at screen center or touch position
		Vector2 screenPoint = Input.touchCount > 0 ? Input.GetTouch(0).position : new Vector2(Screen.width / 2f, Screen.height / 2f);
		
		if (raycastManager != null && raycastManager.Raycast(screenPoint, RaycastHits, TrackableType.PlaneWithinPolygon))
		{
			hasValidPlacementTarget = true;
		}

		// Update UI if state changed
		if (previousHasValidTarget != hasValidPlacementTarget)
		{
			UpdatePlacementUI();
		}

		if (Input.touchCount == 0) return;
		Touch touch = Input.GetTouch(0);
		if (touch.phase != TouchPhase.Began) return;
		if (logDebug) Debug.Log($"BoardPlacementController.Update: Touch began at {touch.position}.");
		if (raycastManager == null || boardPrefab == null)
		{
			if (logDebug) Debug.LogWarning("BoardPlacementController: Missing RaycastManager or BoardPrefab.");
			return;
		}
		if (!raycastManager.Raycast(touch.position, RaycastHits, TrackableType.PlaneWithinPolygon))
		{
			if (logDebug) Debug.Log("BoardPlacementController: No plane hit.");
			return;
		}
		PlaceUsingARRaycastHit(RaycastHits[0]);
	}

	public void ResetPlacement()
	{
		if (placedBoard != null)
		{
			Destroy(placedBoard);
			placedBoard = null;
			if (logDebug) Debug.Log("BoardPlacementController.ResetPlacement: Destroyed placed board.");
		}

		if (placedAnchor != null)
		{
			Destroy(placedAnchor.gameObject);
			placedAnchor = null;
			if (logDebug) Debug.Log("BoardPlacementController.ResetPlacement: Destroyed anchor.");
		}

		if (planeManager != null)
		{
			if (logDebug) Debug.Log("BoardPlacementController.ResetPlacement: Re-enabling planes.");
			SetAllPlanesActive(true);
		}

		// Reset UI state
		hasValidPlacementTarget = false;
		UpdatePlacementUI();
	}

	private void SetAllPlanesActive(bool value)
	{
		foreach (var plane in planeManager.trackables)
		{
			plane.gameObject.SetActive(value);
		}
		planeManager.enabled = value;
		if (logDebug) Debug.Log("BoardPlacementController.SetAllPlanesActive: planes " + (value ? "ENABLED" : "DISABLED"));
	}

	private void PlaceUsingARRaycastHit(ARRaycastHit hit)
	{
		if (boardPrefab == null)
			return;

		Pose pose = new Pose(hit.pose.position, hit.pose.rotation);
		if (logDebug) Debug.Log($"BoardPlacementController: Using hit pose pos={pose.position.ToString("F3")} rot={pose.rotation.eulerAngles.ToString("F1")} ");

		ARAnchor anchor = null;
		if (anchorManager != null)
		{
			ARPlane plane = planeManager != null ? planeManager.GetPlane(hit.trackableId) : null;
			if (plane != null)
			{
				anchor = anchorManager.AttachAnchor(plane, pose);
				if (logDebug) Debug.Log($"BoardPlacementController: AttachAnchor -> {(anchor != null)}");
			}
			else
			{
				// anchor = anchorManager.AddAnchor(pose);
				if (logDebug) Debug.Log($"BoardPlacementController: AddAnchor -> {(anchor != null)}");
			}
		}

		Transform parent = anchor != null ? anchor.transform : null;
		placedBoard = Instantiate(boardPrefab, pose.position, pose.rotation, parent);
		placedAnchor = anchor;
		if (logDebug)
		{
			Debug.Log("BoardPlacementController: Board instantiated at pose " + pose.position.ToString("F3") + (parent != null ? " (parented to anchor)" : " (no anchor parent)"));
		}

		if (placeOnce && planeManager != null)
		{
			if (logDebug) Debug.Log("BoardPlacementController: Disabling plane visualization after placement.");
			SetAllPlanesActive(false);
		}

		// Hide UI after placement
		if (placementUIPanel != null)
		{
			placementUIPanel.SetActive(false);
		}
	}

	private void UpdatePlacementUI()
	{
		if (placementUIPanel == null) return;

		// Show UI panel if board hasn't been placed yet
		bool shouldShowUI = placedBoard == null;
		placementUIPanel.SetActive(shouldShowUI);

		if (!shouldShowUI) return;

		// Update text based on whether we have a valid placement target
		if (hasValidPlacementTarget)
		{
			// Show placement ready message
			if (scanningText != null)
				scanningText.gameObject.SetActive(false);
			if (placementInstructionText != null)
			{
				placementInstructionText.gameObject.SetActive(true);
				placementInstructionText.text = placementReadyMessage;
			}
		}
		else
		{
			// Show scanning message
			if (scanningText != null)
			{
				scanningText.gameObject.SetActive(true);
				scanningText.text = scanningMessage;
			}
			if (placementInstructionText != null)
				placementInstructionText.gameObject.SetActive(false);
		}
	}
}