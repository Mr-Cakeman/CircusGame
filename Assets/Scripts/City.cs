using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "City", menuName = "Circus/City")]
public class City : ScriptableObject {

    public new string name;
    public int citySize;
    public float tipRate;
    public Performer.Type preferredType;
    public Performer.Type dislikedType; 

    List<string> cityNames = new List<string>() {"København", "Aarhus", "Odense", "Aalborg", "Esbjerg", "Randers", "Kolding", "Horsens", "Vejle", "Roskilde", "Herning", "Viby"};
    List<Performer.Type> performerTypes = new List<Performer.Type>() {Performer.Type.Acrobat, Performer.Type.Animal_Handler, Performer.Type.Daredevil, Performer.Type.Entertainer};

    public void GenerateCity()
    {
        name = cityNames[Random.Range(0, cityNames.Count)];

        List<Performer.Type> availableTypes = new List<Performer.Type>(performerTypes);
        preferredType = availableTypes[Random.Range(0, availableTypes.Count)];
        availableTypes.Remove(preferredType);
        dislikedType = availableTypes[Random.Range(0, availableTypes.Count)];

        if (name == "Viby")
        {
            citySize = 1;
            tipRate = 1.3f;
            return;
        }
  
        citySize = Random.Range(1, 6);
        tipRate = Random.Range(1.02f, 1.25f);
    }



}
