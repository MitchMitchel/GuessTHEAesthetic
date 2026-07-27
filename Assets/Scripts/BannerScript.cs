using UnityEngine;

public class BannerScript : MonoBehaviour
{
    [SerializeField]AestheticType typeTarget;
    GameManager gm;
    
    private void Start()
    {
        gm = FindAnyObjectByType<GameManager>();
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent<AestheticScript>(out var aesthetic)) 
        {
            if (typeTarget == aesthetic.Aesthetic)
            {
                Destroy(other.gameObject);
                if (gm != null)
                {
                    gm.TriggerEatScale();
                    gm.RegisterCorrectItem();
                }
                
            }
            else
            {
                if (gm != null)
                {
                    gm.TriggerWrongItemShake(); // Вызываем метод, который мы только что написали в GameManager!
                }
            }
        }
        
    }
}
