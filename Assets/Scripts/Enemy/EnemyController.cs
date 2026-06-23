using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(EnemyMovement))]
[RequireComponent(typeof(EnemyAttackManager))]
[RequireComponent(typeof(EnemyAnimationManager))]
[RequireComponent(typeof(Health))]
[RequireComponent(typeof(PoolableEnemy))]
[RequireComponent(typeof(Droppables))]
public class EnemyController : MonoBehaviour
{
    [SerializeField] private EnemyData enemyData = null;
    private EnemyMovement _movementComponent;
    private EnemyAttackManager _attackComponent;
    private EnemyAnimationManager _animationComponent;
    private EnemyHealth _healthComponent;
    private PoolableEnemy _poolableComponent;
    private Droppables _droppablesComponent;
    private PlayersManager _playersManager;
    private Transform _targetPlayer;

    private void Awake()
    {
        _movementComponent = GetComponent<EnemyMovement>();
        _attackComponent = GetComponent<EnemyAttackManager>();
        _animationComponent = GetComponent<EnemyAnimationManager>();
        _healthComponent = GetComponent<EnemyHealth>();
        _poolableComponent = GetComponent<PoolableEnemy>();
        _droppablesComponent = GetComponent<Droppables>();
    }

    internal void Initialize(PlayersManager playersManager, Transform healthBarHolder)
    {
        _playersManager = playersManager;
        _healthComponent.Initialize(enemyData.MaxHealth, healthBarHolder, this);
        _animationComponent.Initialize();
        Spawn();
    }

    private void Update()
    {
        StateMachine();
    }

    private void StateMachine()
    {
        if (_healthComponent.IsAlive)
        {
            CheckActualState();
        }
        else if (!_healthComponent.IsAlive) 
        {
            _droppablesComponent.DropRandom();
            _poolableComponent.ReturnToPool();
        }
    }

    private void CheckActualState()
    {
        if (_animationComponent.IsSpawning)
        {
            return;
        }
        else if (_animationComponent.IsDamaged)
        {
            return;
        }
        else if (_targetPlayer == null)
        {
            FindTarget();
        }
        else if (_attackComponent.AttackList[_attackComponent.ActualAttackNumber].IsInRange(_targetPlayer.position))
        {
            Attack();
        }
        else if (!_animationComponent.IsAttacking)
        {
            Chase();
        }
    }

    private void Spawn()
    {
        if (_animationComponent.IsSpawning)
        {
            return;
        }
        _animationComponent.SetIsSpawning(true);
    }

    private void FindTarget()
    {
        _targetPlayer = _playersManager.GetRandomPlayerTransform();
    }

    private void Chase()
    {
        if (_animationComponent.IsAttacking)
        {
            return;
        }
        _animationComponent.SetIsMoving(true);
        _movementComponent.MoveTo(_targetPlayer.position);
    }

    private void Attack()
    {
        if (_animationComponent.IsAttacking)
        {
            return;
        }
        _movementComponent.RotateTowards(_targetPlayer.position);
        _movementComponent.StopMoving();
        _animationComponent.SetIsMoving(false);

        if (_attackComponent.AttackList[_attackComponent.ActualAttackNumber].IsReady)
        {
            _attackComponent.PrepareForNextAttack(_targetPlayer.position);
            _animationComponent.SetIsAttacking(_attackComponent.ActualAttackNumber);
        }
    }
    
    internal void TookDamage()
    {
        _animationComponent.SetIsDamaged();
    }
}
