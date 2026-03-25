using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class DoorOpenDevice : MonoBehaviour
{
    [SerializeField] Vector3 dPos;
    private Vector3 initial_pos;
    private bool open = false;

    public void Operate()
    {
        if (open)
        {
            if (transform.position == initial_pos + dPos)
            {
                Vector3 pos = transform.position - dPos;
                transform.DOMove(pos, 2.0f);
                open = !open;
            }
        }
        else
        {
            if (transform.position == initial_pos)
            {
                Vector3 pos = transform.position + dPos;
                transform.DOMove(pos, 2.0f);
                open = !open;
            }
        }
    }

    public void Activate()
    {
        if (!open)
        {
            if (transform.position == initial_pos)
            {
                Vector3 pos = transform.position + dPos;
                transform.DOMove(pos, 2.0f);
                open = true;
            }
        }
    }

    public void Deactivate()
    {
        if (open)
        {
            if (transform.position == initial_pos + dPos)
            {
                Vector3 pos = transform.position - dPos;
                transform.DOMove(pos, 2.0f);
                open = false;
            }
        }
    }

    public bool GetOpen()
    {
        return open;
    }

    // Start is called before the first frame update
    void Start()
    {
        initial_pos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {

    }
}
