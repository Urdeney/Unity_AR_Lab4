using UnityEngine;

public class DisappearOnTap : MonoBehaviour
{
    private void Update()
    {
        // ��������� ������� �� �����
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            // ������� ��� �� ������ � ����� �������
            Ray ray = Camera.main.ScreenPointToRay(Input.GetTouch(0).position);
            RaycastHit hit;

            // ���������, ����� �� ��� � ������
            if (Physics.Raycast(ray, out hit))
            {
                // ���� ����� � ���� ������ - �������� ���
                if (hit.collider.gameObject == this.gameObject)
                {
                    this.gameObject.SetActive(false);
                }
            }
        }

        // ����� ������������ ����� ����� ��� ������������ � ���������
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                if (hit.collider.gameObject == this.gameObject)
                {
                    this.gameObject.SetActive(false);
                }
            }
        }
    }
}