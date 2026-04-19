using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Performer", menuName = "Circus/Performer")]
public class Performer : ScriptableObject {

    public new string name;

    public enum Type {Animal_Handler, Entertainer, Acrobat, Daredevil};
    public Type type;
    public string description;
    public Sprite icon;
    public List<float> modifiers;

    [SerializeField, Range(1,100)]
    public int riskLevel;
    public int hypeLevel;
    public int moraleLevel;
    public int price;
    public int rentPrice;

    public enum PerformerState {Active, InBackstage, Shop, Performing, Null};
    public PerformerState state = PerformerState.Null;
    public int index = -1;
    

    public Performer CreatePerformer()
    {
        Performer newPerformer = CreateInstance<Performer>();

        newPerformer.name = name;
        newPerformer.type = type;
        newPerformer.description = description;
        newPerformer.icon = icon;
        newPerformer.modifiers = new List<float>(modifiers);
        newPerformer.riskLevel = riskLevel;
        newPerformer.hypeLevel = hypeLevel;
        newPerformer.moraleLevel = moraleLevel;
        newPerformer.price = price;
        newPerformer.rentPrice = rentPrice;
        newPerformer.state = state;
        newPerformer.index = index;
        
        return newPerformer;
    }
}

