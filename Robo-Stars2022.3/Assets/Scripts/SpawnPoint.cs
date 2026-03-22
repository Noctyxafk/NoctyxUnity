using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    [SerializeField] private new GameObject renderer;

    private void Start()
    {
        renderer.SetActive(false);
    }
    
}
