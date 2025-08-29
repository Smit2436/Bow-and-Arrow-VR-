using UnityEngine;
using System.Collections;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class ArrowSpawnner : MonoBehaviour
{
    [SerializeField] private GameObject _arrowPrefabe;
    [SerializeField] private GameObject _notchPoint;
    [SerializeField] private float _spawnDelay = 1f;

    private XRGrabInteractable _bow;
    private XRPullInteractable _pullInteractable;
    private bool _arrowNotched = false;
    private GameObject _currentArrow = null;

    private void Start()
    {
        _bow = GetComponent<XRGrabInteractable>();
        _pullInteractable = GetComponentInChildren<XRPullInteractable>();

        if(_pullInteractable != null )
        {
            _pullInteractable.pullActionReleased += NotchEmpty;
        }
    }

    private void OnDestroy()
    {
        if(_pullInteractable != null)
        {
            _pullInteractable.pullActionReleased -= NotchEmpty;
        }
    }
    private void Update()
    {
        if (_bow.isSelected && !_arrowNotched)
        {
            _arrowNotched=true;
            StartCoroutine(DelayedSpawn());
        }

        if(!_bow.isSelected && _currentArrow != null)
        {
            Destroy(_currentArrow);
            NotchEmpty(1f);
        }
    }

    private void NotchEmpty(float value)
    {
        _arrowNotched = false;
        _currentArrow = null;
    }

    private IEnumerator DelayedSpawn()
    {
        yield return new WaitForSeconds(_spawnDelay);

        _currentArrow = Instantiate(_arrowPrefabe, _notchPoint.transform);

        ArrowLauncher launcher = _currentArrow.GetComponent<ArrowLauncher>();
        if(launcher != null && _pullInteractable == null)
        {
            launcher.Initialize(_pullInteractable);
        }
    }
}