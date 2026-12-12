using TMPro;
using UnityEngine;

public class FoodPickupScript : MonoBehaviour
{
    //Int value to use as display for food images on canvas
    private int FoodValue = 0;

    public TextMeshProUGUI foodText;

    //check for tag of collided object (for example foodPickup tag)
    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "FoodPickup")
        {
            //increase current value by 1
            FoodValue++;
            foodText.text = "FoodValue: " + FoodValue.ToString();

            Debug.Log(FoodValue);
            Destroy(other.gameObject);
        }
    }
}
