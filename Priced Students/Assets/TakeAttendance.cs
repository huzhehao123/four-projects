using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class TakeAttendance : MonoBehaviour
{
    public GameObject nameTipCanvas;
    public Text nameText;

    private LayerMask studentLayerMask;

    void Start()
    {
        studentLayerMask = LayerMask.GetMask("Student");
        nameTipCanvas.SetActive(false);
    }

    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());

            if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, studentLayerMask))
            {
                nameTipCanvas.SetActive(true);
                nameText.text = hit.collider.gameObject.name;
            }
            else
            {

                nameTipCanvas.SetActive(false);
            }
        }
    }
}