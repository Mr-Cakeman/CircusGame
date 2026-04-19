using System.Collections.Generic;
using UnityEngine;

public class CardSpawner : MonoBehaviour
{
    private Player playerScript;
    public GameObject performerCard;
    public Canvas canvas;

    void Awake()
    {

    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerScript = FindAnyObjectByType<Player>();
        var startPosition = transform.position;
        foreach (var performerEntry in playerScript.performers.Values)
        {
            var performer = Instantiate(performerCard, startPosition, Quaternion.identity);
            performer.transform.SetParent(transform);
            performer.transform.localScale = Vector3.one;
            performer.GetComponent<PerformerCard>().performer = performerEntry;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
