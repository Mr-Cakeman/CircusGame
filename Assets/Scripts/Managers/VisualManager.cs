using UnityEngine;

public class VisualManager : MonoBehaviour
{
    public static VisualManager instance;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        instance = this;
    } 

}
