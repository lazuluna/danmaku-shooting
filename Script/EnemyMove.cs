using UnityEngine;
using System.Collections;

public enum EnemyMoveType
{
    Straight,
    RightHorizontal,
    LeftHorizontal
}

public class EnemyMove : MonoBehaviour
{
    [Header("移動タイプ")]
    [SerializeField] private EnemyMoveType moveType;

    [Header("共通")]
    [SerializeField] private float speed = 1f;

    void Start()
    {
        switch (moveType)
        {
            case EnemyMoveType.Straight:
                StartCoroutine(StraightMove());
                break;

            case EnemyMoveType.RightHorizontal:
                StartCoroutine(RightMove());
                break;

            case EnemyMoveType.LeftHorizontal:
                StartCoroutine(LeftMove());
                break;
        }
    }

    IEnumerator StraightMove()
    {
        while (true)
        {
            transform.Translate(Vector2.down * speed * Time.deltaTime);
            yield return null;
        }
    }

    IEnumerator RightMove()
    {
        while (true)
        {
            transform.Translate(Vector2.right * speed * Time.deltaTime);
            yield return null;
        }
    }

    IEnumerator LeftMove()
    {
        while (true)
        {
            transform.Translate(Vector2.left * speed * Time.deltaTime);
            yield return null;
        }
    }
}
