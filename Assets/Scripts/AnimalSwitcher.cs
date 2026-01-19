using UnityEngine;

public class AnimalSwitcher : MonoBehaviour
{
    [Header("��� ������� ��������")]
    public GameObject dogPrefab;
    public GameObject catPrefab;

    private GameObject currentAnimal;
    private bool isDog = true;

    void Start()
    {
        CreateDog();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            CheckClick();
        }
    }

    void CheckClick()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            // ���� �������� �� ������� ��������
            if (hit.collider.gameObject == currentAnimal)
            {
                SwitchAnimal();
            }
        }
    }

    void SwitchAnimal()
    {
        // ������� ������� ��������
        if (currentAnimal != null)
        {
            Destroy(currentAnimal);
        }

        // ������� ������ ��������
        if (isDog)
        {
            CreateCat();
        }
        else
        {
            CreateDog();
        }
    }

    void CreateDog()
    {
        if (dogPrefab != null)
        {
            currentAnimal = Instantiate(dogPrefab, transform.position, transform.rotation);
            isDog = true;
            Debug.Log("������� ������");
        }
    }

    void CreateCat()
    {
        if (catPrefab != null)
        {
            currentAnimal = Instantiate(catPrefab, transform.position, transform.rotation);
            isDog = false;
            Debug.Log("������ ���");
        }
    }
}