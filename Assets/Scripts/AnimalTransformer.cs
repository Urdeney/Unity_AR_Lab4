using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;

public class AnimalTransformer : MonoBehaviour
{
    [Header("Игровые объекты")]
    public GameObject catPrefab;

    [Header("AR менеджер")]
    public ARTrackedImageManager trackedImageManager;

    private float rotationSpeed = 90f;
    private Vector3 rotationAxis = Vector3.up;
    private Space rotationSpace = Space.World;

    private bool isRotating = false;

    private GameObject currentAnimal;

    void Start()
    {

        if (trackedImageManager == null)
        {
            trackedImageManager = FindObjectOfType<ARTrackedImageManager>();
        }

        if (trackedImageManager != null)
        {
            trackedImageManager.trackedImagesChanged += OnTrackedImagesChanged;
        }
    }

    void OnDestroy()
    {
        if (trackedImageManager != null)
        {
            trackedImageManager.trackedImagesChanged -= OnTrackedImagesChanged;
        }
    }

    void Update()
    {
        AnimalRotate();

        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            HandleTouch(Input.GetTouch(0).position);
        }

#if UNITY_EDITOR
        if (Input.GetMouseButtonDown(0))
        {
            HandleTouch(Input.mousePosition);
        }
#endif
    }

    void HandleTouch(Vector2 touchPosition)
    {
        if (currentAnimal == null) return;

        Ray ray = Camera.main.ScreenPointToRay(touchPosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            bool hitAnimal = false;

            if (hit.collider.gameObject == currentAnimal)
            {
                hitAnimal = true;
            }
            else if (hit.collider.transform.IsChildOf(currentAnimal.transform))
            {
                hitAnimal = true;
            }
            else if (hit.collider.CompareTag("Animal"))
            {
                hitAnimal = true;
            }

            if (hitAnimal)
            {
                isRotating = !isRotating;
            }
        }
    }

    void OnTrackedImagesChanged(ARTrackedImagesChangedEventArgs eventArgs)
    {
       //Debug.Log("Images changed in function" + eventArgs);
        foreach (var trackedImage in eventArgs.added)
        {
            if (trackedImage.referenceImage.name == "Similio_cat" && currentAnimal == null)
            {
                SpawnInitialAnimal(trackedImage.transform);
            }
        }

        foreach (var trackedImage in eventArgs.updated)
        {
            if (trackedImage.trackingState == UnityEngine.XR.ARSubsystems.TrackingState.Tracking)
            {
                if (currentAnimal == null && trackedImage.referenceImage.name == "Similio_cat")
                {                    
                    SpawnInitialAnimal(trackedImage.transform);
                }
            }
        }

        foreach (var trackedImage in eventArgs.removed)
        {
            if (currentAnimal != null && currentAnimal.transform.parent == trackedImage.transform)
            {
                Destroy(currentAnimal);
                currentAnimal = null;
            }
        }
    }
    void SpawnInitialAnimal(Transform imageTransform)
    {
        if (currentAnimal != null) return;
        if (catPrefab == null) return;

        currentAnimal = Instantiate(catPrefab, imageTransform.position, imageTransform.rotation, imageTransform);

    }

    void AnimalRotate()
    {
        Debug.Log("IS ROTATING " + isRotating);
        if (isRotating) {
            float rotationAmount = rotationSpeed * Time.deltaTime * 5;
            currentAnimal.transform.Rotate(rotationAxis * rotationAmount, rotationSpace);
        }
    }

}