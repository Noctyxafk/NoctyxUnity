using System.Collections.Generic;
using UnityEngine.InputSystem;
using Photon.Pun;
using System.IO;
using UnityEngine;

public class AIM : MonoBehaviour
{
    [SerializeField] private Transform spawnPosition;
    [SerializeField] private List<GameObject> allTargets;
    [SerializeField] private GameObject targetCylinder;
    [SerializeField] private float range;
    private PlayerMovement _inputs;
    private PhotonView _pv;
    private CharacterController _controller;
    private GameObject _targetObject;
    private bool _canSearch = true;
    private int _targetCount;

    private void Awake()
    {
        _inputs = new PlayerMovement();
        _controller = GetComponent<CharacterController>();
        _pv = GetComponentInParent<PhotonView>();
    }

    private void Start()
    {
        if (!_pv.IsMine) return;
        targetCylinder.SetActive(false);
        _inputs.CharacterController.ChangeTarget.started += SelectNewTarget;
        _inputs.CharacterController.Fire.started += OnFire;
    }
    
    private void OnEnable()
    {
        _inputs.CharacterController.Enable();
    }

    private void OnDisable()
    {
        _inputs.CharacterController.Disable();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, range);
    }

    public void SetTargetStatus(bool isTarget)
    {
        targetCylinder.SetActive(isTarget);
    }

    private void SelectTarget()
    {
        if (_controller.velocity == Vector3.zero)
        {
            if(_canSearch) InvokeRepeating(nameof(Calculate), 0f, 0.5f);
        }
        else
        {
            if (_targetObject != null)
            {
                _targetObject.GetComponent<AIM>().SetTargetStatus(false);
                _targetObject = null;
            }

            _canSearch = true;
            CancelInvoke();
        }
    }

    private void Calculate()
    {
        _canSearch = false;
        allTargets.Clear();
        RaycastHit[] hits = Physics.SphereCastAll(transform.position, range, transform.position, range);
        foreach (RaycastHit hit in hits)
        {
            GameObject tempObj = hit.collider.gameObject;
            if (tempObj.GetComponent<CharacterController>() && !tempObj.GetComponentInParent<PhotonView>().IsMine)
            {
                allTargets.Add(tempObj);
            }
        }
        SelectNewTarget();
    }

    private void SelectNewTarget()
    {
        foreach (GameObject obj in allTargets)
        {
            obj.GetComponent<AIM>().SetTargetStatus(false);
        }

        if (_targetCount >= allTargets.Count)
        {
            _targetCount = 0;
        }

        _targetObject = allTargets[_targetCount];
        allTargets[_targetCount].GetComponent<AIM>().SetTargetStatus(true);
    }
    
    private void SelectNewTarget(InputAction.CallbackContext context)
    {
        _targetCount++;
        foreach (GameObject obj in allTargets)
        {
            obj.GetComponent<AIM>().SetTargetStatus(false);
        }

        if (_targetCount >= allTargets.Count)
        {
            _targetCount = 0;
        }

        _targetObject = allTargets[_targetCount];
        allTargets[_targetCount].GetComponent<AIM>().SetTargetStatus(true);
    }

    private void FixedUpdate()
    {
        if (!_pv.IsMine) return;
        SelectTarget();
    }

    private void OnFire(InputAction.CallbackContext context)
    {
        if (_targetObject != null)
        {
            Vector3 dir = (_targetObject.transform.position - transform.position).normalized;
            GameObject temp = PhotonNetwork.Instantiate(Path.Combine("FireBall"),
                spawnPosition.position, Quaternion.identity);
            temp.GetComponent<Bullet>().StartMove(dir);
            Physics.IgnoreCollision(temp.GetComponent<Collider>(), transform.GetComponent<Collider>());
        }
    }
    
}
