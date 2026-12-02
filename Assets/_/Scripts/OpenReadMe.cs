using UnityEngine;
using System.Collections;

public class OpenReadMe : MonoBehaviour
{
    public void OpenURL()
    {
        Application.OpenURL("https://github.com/AnneJulieLabrie/final_labrie-annejulie.git");
        Debug.Log("is this working?");
    }

}