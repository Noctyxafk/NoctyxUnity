using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFolow : MonoBehaviour
{
    [SerializeField] private GameObject mainCharacter;
    [SerializeField] private float returnSpeed;
    [SerializeField] private float height;
    [SerializeField] private float rearDistance;
    private Vector3 cameraOffset;
    private Vector3 currentVector;
    // Start is called before the first frame update
    void Start()
    {
        transform.position = new Vector3(mainCharacter.transform.position.x,
        mainCharacter.transform.position.y + height, mainCharacter.transform.position.z
        - rearDistance);
        transform.rotation = Quaternion.LookRotation(mainCharacter.transform.position
        - transform.position);
    }

    public void SetOffset(Vector3 offset)
    {
        if (offset.z < 0)
            cameraOffset = offset * 10; //în timp ce vă deplasați "în jos" pe hartă, camera se va retrage mai mult decât...
        else if (offset.z > 0)
            cameraOffset = offset * 3; // în sus
        else
            cameraOffset = offset * 8; // retragere la miscarea la stânga și la dreapta
    }

    private void CameraMove()
    {
        currentVector = new Vector3(mainCharacter.transform.position.x + cameraOffset.x,
            mainCharacter.transform.position.y + height, (mainCharacter.transform.position.z
        - rearDistance) + cameraOffset.z);

        transform.position = Vector3.Lerp(transform.position, currentVector, returnSpeed
        * Time.deltaTime);
    }

    // Update is called once per frame
    void Update()
    {
        CameraMove();
    }
}
