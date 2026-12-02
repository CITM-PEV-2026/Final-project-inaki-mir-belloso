using UnityEngine;
using UnityEngine.Events;

public class WorldManagerScript : MonoBehaviour
{
    // Acces global desde qualsevol script
    public static WorldManagerScript Instance;

    // Estat del món: -1 = distopic 0 = neutral +1 = utopic
    [Range(-1f, 1f)]
    public float worldState = 0f;

    // Event que altres objectes poden escoltar (envia el nou estat)
    public UnityEvent<float> OnWorldStateChanged;
    
    void Awake()
    {
        Instance = this;
    }

    // Reb un modificador (+ cap a utopia, - cap a distopia)
    public void ModifyState(float amount)
    {
        float previousState = worldState;

        // Sumar i limitar al rang -1 / +1
        worldState = Mathf.Clamp(worldState + amount, -1f, 1f);

        // Si ha canviat, avisar a qui està escoltant
        if (worldState != previousState)
        {
            Debug.Log("World state: " + worldState);
            OnWorldStateChanged.Invoke(worldState);
        }
    }
}