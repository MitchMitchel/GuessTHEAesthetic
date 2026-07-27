using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class HandCursorController : MonoBehaviour
{
    [SerializeField] GameObject openHand;
    [SerializeField] GameObject closeHand;
    Rigidbody2D rbHand;
    
    private Transform draggedObject;
    void Start()
    {
        //rbHand = GetComponent<Rigidbody2D>();
        openHand.SetActive(true);
        closeHand.SetActive(false);
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Mouse.current != null)
        {
            // 1. Берем позицию с экрана и выставляем Z по глубине камеры
            Vector3 mouseScreenPos = Mouse.current.position.ReadValue();
            mouseScreenPos.z = -Camera.main.transform.position.z;

            // 2. Переводим в координаты мира и привязываем к объекту
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(mouseScreenPos);
            mousePos.z = 0f;
            transform.position = mousePos;
            
            // 3. Проверяем нажатие кнопки через NEW Input System
            if (Mouse.current.leftButton.isPressed)
            {
                closeHand.SetActive(true);
                openHand.SetActive(false);
                if (draggedObject == null)
                {
                    Collider2D hitObject = Physics2D.OverlapPoint(mousePos);
                    if (hitObject != null && hitObject.CompareTag("Item"))
                    {
                        draggedObject = hitObject.transform;
                        Debug.Log($"Рука схватила объект: {draggedObject.name}", draggedObject.gameObject);

                    }
                }         
                if (draggedObject != null)
                {
                    draggedObject.position = mousePos;
                }
            }
            else
            {
                openHand.SetActive(true);
                closeHand.SetActive(false);
                draggedObject = null;
            }
        }

    }
}
