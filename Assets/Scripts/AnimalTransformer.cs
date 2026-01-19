using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class AnimalTransformer : MonoBehaviour
{
    [Header("Игровые объекты")]
    public GameObject dogPrefab;
    public GameObject catPrefab;

    [Header("AR менеджер")]
    public ARTrackedImageManager trackedImageManager;

    [Header("Звуковые файлы")]
    public AudioClip dogSound;
    public AudioClip catSound;
    public float soundVolume = 1.0f;

    private GameObject currentAnimal;
    private bool isDog = true;
    private AudioSource audioSource;

    void Start()
    {
        // AudioSource
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.volume = soundVolume;

        //AR Tracked Image Manager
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
                TransformAnimal();
            }
        }
    }

    void OnTrackedImagesChanged(ARTrackedImagesChangedEventArgs eventArgs)
    {
        Debug.Log("Images changed in function" + eventArgs);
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

    //TODO fix model not apearing
    void SpawnInitialAnimal(Transform imageTransform)
    {
        if (currentAnimal != null) return;
        if (dogPrefab == null) return;

        currentAnimal = Instantiate(dogPrefab, imageTransform.position, imageTransform.rotation);
        currentAnimal.transform.SetParent(imageTransform);
        isDog = true;

        SetupCollider(currentAnimal);
        PlayAnimalSound(true);
    }

    void TransformAnimal()
    {
        if (currentAnimal == null) return;

        Vector3 position = currentAnimal.transform.position;
        Quaternion rotation = currentAnimal.transform.rotation;
        Transform parent = currentAnimal.transform.parent;

        Destroy(currentAnimal);

        GameObject newAnimal;
        if (isDog)
        {
            if (catPrefab == null) return;
            newAnimal = Instantiate(catPrefab, position, rotation);
            PlayAnimalSound(false);
        }
        else
        {
            newAnimal = Instantiate(dogPrefab, position, rotation);
            PlayAnimalSound(true);
        }

        newAnimal.transform.SetParent(parent);
        currentAnimal = newAnimal;
        isDog = !isDog;

        SetupCollider(currentAnimal);
    }

    void PlayAnimalSound(bool isDogSound)
    {
        if (audioSource == null) return;

        AudioClip clipToPlay = isDogSound ? dogSound : catSound;

        if (clipToPlay != null)
        {
            audioSource.PlayOneShot(clipToPlay);
        }
    }

    void SetupCollider(GameObject animal)
    {
        Collider collider = animal.GetComponentInChildren<Collider>();

        if (collider == null)
        {
            collider = animal.AddComponent<BoxCollider>();
        }

        collider.isTrigger = false;
        animal.tag = "Animal";
    }
}