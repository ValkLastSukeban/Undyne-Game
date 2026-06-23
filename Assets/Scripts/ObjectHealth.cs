using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Droppables))]
public class ObjectHealth : Health
{
    [SerializeField] private DestructableObjectData _destructableObjectData = null;
    [SerializeField] private Droppables _droppables = null;

    internal override void OnValidate()
    {
        if (_destructableObjectData == null)
        {
            Debug.LogWarning(gameObject.name + " has no object data asigned");
        }
        base.OnValidate();
    }
    private void Awake()
    {
        if (_droppables == null)
        {
            _droppables.GetComponent<Droppables>();
        }
    }

    internal void Initialize(Transform healthBarHolder)
    {
        base.Initialize(_destructableObjectData.MaxHealth);
        (base._healthBar as ObjectHealthbar).Initialize(healthBarHolder);
    }

    internal override void Die()
    {
        base.Die();
        _droppables.DropRandom();
        gameObject.SetActive(false);
    }
}
