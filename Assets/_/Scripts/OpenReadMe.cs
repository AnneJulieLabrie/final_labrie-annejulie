using UnityEngine;
using System.Collections;

public class OpenReadMe : MonoBehaviour
{
    public void OpenURL()
    {
        Application.OpenURL("");
        Debug.Log("is this working?");
    }

}