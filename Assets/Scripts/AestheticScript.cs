using UnityEngine;

public class AestheticScript : MonoBehaviour
{
    [SerializeField] private AestheticType aesthetic;
    public AestheticType Aesthetic => aesthetic;
    
}
public enum AestheticType
{
    Y2k,
    DarkAcademia,
    GoblinCore,
    CottageCore,
    IndieKid,
    Vaporwave

}
