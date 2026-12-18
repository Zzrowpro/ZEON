
using DG.Tweening;
using UnityEngine;

public class ProjectileCrateRemodel : MonoBehaviour
{

    void Update()
    {
        HandleMovement();
    }


    private void HandleMovement()
    {
        transform.position = transform.parent.position;
        transform.DORotate(new Vector3(0, 0, 360), 2f, RotateMode.FastBeyond360).SetRelative(true).SetEase(Ease.Linear).SetLoops(-1);
    }


}
