using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using System.Reflection;

namespace Mod
{
    public class StandToUser : MonoBehaviour
    {
      public GameObject Stand;
      public GameObject User;
      public bool TransferDamage = true;
      public bool DieOnDeath = true;

      public void Start()
      {
        foreach (var limbs in gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
      limbs.gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("rogalaageas", "Toggle Exist After Death", "Toggle Exist After Death", new UnityAction[1]
            {
                (UnityAction) (() => 
                {
                    if (DieOnDeath)
                    {
                      DieOnDeath = false;
                    }
                    else
                    {
                      DieOnDeath = true;
                    }
                })
            }));
                        }
      }

      public void Update()
      {
        if (TransferDamage)
        {
          if (User.gameObject.GetComponent<PersonBehaviour>().Consciousness < 1)
          {
            if (User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Active)
            {
              if (DieOnDeath)
              {
              User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().Use();
              }
            }
          }
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<LimbBehaviour>().BruiseCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<LimbBehaviour>().BruiseCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<LimbBehaviour>().Numbness = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<LimbBehaviour>().Numbness;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<LimbBehaviour>().Health = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<LimbBehaviour>().Health / 3f;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<LimbBehaviour>().Health = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<LimbBehaviour>().Health / 3f;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.currentDamagePointCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.currentDamagePointCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePointTimeStamps = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePointTimeStamps;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePoints = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePoints;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<CirculationBehaviour>().IsPump = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<CirculationBehaviour>().IsPump;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<CirculationBehaviour>().IsDisconnected = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<CirculationBehaviour>().IsDisconnected;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<CirculationBehaviour>().GunshotWoundCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<CirculationBehaviour>().GunshotWoundCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<CirculationBehaviour>().StabWoundCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<CirculationBehaviour>().StabWoundCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<LimbBehaviour>().BruiseCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<LimbBehaviour>().BruiseCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<LimbBehaviour>().Numbness = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<LimbBehaviour>().Numbness;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<LimbBehaviour>().Health = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<LimbBehaviour>().Health / 3f;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<LimbBehaviour>().Health = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<LimbBehaviour>().Health / 3f;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.currentDamagePointCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.currentDamagePointCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePointTimeStamps = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePointTimeStamps;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePoints = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePoints;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<CirculationBehaviour>().IsPump = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<CirculationBehaviour>().IsPump;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<CirculationBehaviour>().IsDisconnected = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<CirculationBehaviour>().IsDisconnected;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<CirculationBehaviour>().GunshotWoundCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<CirculationBehaviour>().GunshotWoundCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<CirculationBehaviour>().StabWoundCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<CirculationBehaviour>().StabWoundCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<LimbBehaviour>().BruiseCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<LimbBehaviour>().BruiseCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<LimbBehaviour>().Numbness = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<LimbBehaviour>().Numbness;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<LimbBehaviour>().Health = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<LimbBehaviour>().Health / 3f;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<LimbBehaviour>().Health = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<LimbBehaviour>().Health / 3f;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.currentDamagePointCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.currentDamagePointCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePointTimeStamps = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePointTimeStamps;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePoints = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePoints;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<CirculationBehaviour>().IsPump = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<CirculationBehaviour>().IsPump;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<CirculationBehaviour>().IsDisconnected = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<CirculationBehaviour>().IsDisconnected;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<CirculationBehaviour>().GunshotWoundCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<CirculationBehaviour>().GunshotWoundCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<CirculationBehaviour>().StabWoundCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.GetComponent<CirculationBehaviour>().StabWoundCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<LimbBehaviour>().BruiseCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<LimbBehaviour>().BruiseCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<LimbBehaviour>().Numbness = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<LimbBehaviour>().Numbness;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<LimbBehaviour>().Health = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<LimbBehaviour>().Health / 3f;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<LimbBehaviour>().Health = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<LimbBehaviour>().Health / 3f;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.currentDamagePointCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.currentDamagePointCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePointTimeStamps = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePointTimeStamps;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePoints = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePoints;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<CirculationBehaviour>().IsPump = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<CirculationBehaviour>().IsPump;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<CirculationBehaviour>().IsDisconnected = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<CirculationBehaviour>().IsDisconnected;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<CirculationBehaviour>().GunshotWoundCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<CirculationBehaviour>().GunshotWoundCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<CirculationBehaviour>().StabWoundCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<CirculationBehaviour>().StabWoundCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.GetComponent<LimbBehaviour>().BruiseCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.GetComponent<LimbBehaviour>().BruiseCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.GetComponent<LimbBehaviour>().Numbness = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.GetComponent<LimbBehaviour>().Numbness;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.GetComponent<LimbBehaviour>().Health = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.GetComponent<LimbBehaviour>().Health / 3f;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.GetComponent<LimbBehaviour>().Health = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.GetComponent<LimbBehaviour>().Health / 3f;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.currentDamagePointCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.currentDamagePointCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePointTimeStamps = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePointTimeStamps;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePoints = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePoints;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.GetComponent<CirculationBehaviour>().IsPump = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.GetComponent<CirculationBehaviour>().IsPump;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.GetComponent<CirculationBehaviour>().IsDisconnected = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.GetComponent<CirculationBehaviour>().IsDisconnected;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.GetComponent<CirculationBehaviour>().GunshotWoundCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.GetComponent<CirculationBehaviour>().GunshotWoundCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.GetComponent<CirculationBehaviour>().StabWoundCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.GetComponent<CirculationBehaviour>().StabWoundCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.GetComponent<LimbBehaviour>().BruiseCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.GetComponent<LimbBehaviour>().BruiseCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.GetComponent<LimbBehaviour>().Numbness = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.GetComponent<LimbBehaviour>().Numbness;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.GetComponent<LimbBehaviour>().Health = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.GetComponent<LimbBehaviour>().Health / 3f;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.GetComponent<LimbBehaviour>().Health = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.GetComponent<LimbBehaviour>().Health / 3f;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.currentDamagePointCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.currentDamagePointCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePointTimeStamps = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePointTimeStamps;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePoints = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePoints;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.GetComponent<CirculationBehaviour>().IsPump = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.GetComponent<CirculationBehaviour>().IsPump;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.GetComponent<CirculationBehaviour>().IsDisconnected = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.GetComponent<CirculationBehaviour>().IsDisconnected;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.GetComponent<CirculationBehaviour>().GunshotWoundCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.GetComponent<CirculationBehaviour>().GunshotWoundCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.GetComponent<CirculationBehaviour>().StabWoundCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.GetComponent<CirculationBehaviour>().StabWoundCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.GetComponent<LimbBehaviour>().BruiseCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.GetComponent<LimbBehaviour>().BruiseCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.GetComponent<LimbBehaviour>().Numbness = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.GetComponent<LimbBehaviour>().Numbness;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.GetComponent<LimbBehaviour>().Health = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.GetComponent<LimbBehaviour>().Health / 3f;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.GetComponent<LimbBehaviour>().Health = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.GetComponent<LimbBehaviour>().Health / 3f;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.currentDamagePointCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.currentDamagePointCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePointTimeStamps = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePointTimeStamps;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePoints = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePoints;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.GetComponent<CirculationBehaviour>().IsPump = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.GetComponent<CirculationBehaviour>().IsPump;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.GetComponent<CirculationBehaviour>().IsDisconnected = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.GetComponent<CirculationBehaviour>().IsDisconnected;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.GetComponent<CirculationBehaviour>().GunshotWoundCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.GetComponent<CirculationBehaviour>().GunshotWoundCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.GetComponent<CirculationBehaviour>().StabWoundCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.GetComponent<CirculationBehaviour>().StabWoundCount;
         User.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.GetComponent<LimbBehaviour>().BruiseCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.GetComponent<LimbBehaviour>().BruiseCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.GetComponent<LimbBehaviour>().Numbness = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.GetComponent<LimbBehaviour>().Numbness;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.GetComponent<LimbBehaviour>().Health = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.GetComponent<LimbBehaviour>().Health / 3f;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.GetComponent<LimbBehaviour>().Health = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.GetComponent<LimbBehaviour>().Health / 3f;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.currentDamagePointCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.currentDamagePointCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePointTimeStamps = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePointTimeStamps;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePoints = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePoints;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.GetComponent<CirculationBehaviour>().IsPump = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.GetComponent<CirculationBehaviour>().IsPump;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.GetComponent<CirculationBehaviour>().IsDisconnected = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.GetComponent<CirculationBehaviour>().IsDisconnected;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.GetComponent<CirculationBehaviour>().GunshotWoundCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.GetComponent<CirculationBehaviour>().GunshotWoundCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.GetComponent<CirculationBehaviour>().StabWoundCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.GetComponent<CirculationBehaviour>().StabWoundCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.GetComponent<LimbBehaviour>().BruiseCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.GetComponent<LimbBehaviour>().BruiseCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.GetComponent<LimbBehaviour>().Numbness = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.GetComponent<LimbBehaviour>().Numbness;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.GetComponent<LimbBehaviour>().Health = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.GetComponent<LimbBehaviour>().Health / 3f;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.GetComponent<LimbBehaviour>().Health = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.GetComponent<LimbBehaviour>().Health / 3f;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.currentDamagePointCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.currentDamagePointCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePointTimeStamps = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePointTimeStamps;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePoints = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePoints;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.GetComponent<CirculationBehaviour>().IsPump = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.GetComponent<CirculationBehaviour>().IsPump;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.GetComponent<CirculationBehaviour>().IsDisconnected = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.GetComponent<CirculationBehaviour>().IsDisconnected;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.GetComponent<CirculationBehaviour>().GunshotWoundCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.GetComponent<CirculationBehaviour>().GunshotWoundCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.GetComponent<CirculationBehaviour>().StabWoundCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.GetComponent<CirculationBehaviour>().StabWoundCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.GetComponent<LimbBehaviour>().BruiseCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.GetComponent<LimbBehaviour>().BruiseCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.GetComponent<LimbBehaviour>().Numbness = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.GetComponent<LimbBehaviour>().Numbness;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.GetComponent<LimbBehaviour>().Health = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.GetComponent<LimbBehaviour>().Health / 3f;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.GetComponent<LimbBehaviour>().Health = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.GetComponent<LimbBehaviour>().Health / 3f;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.currentDamagePointCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.currentDamagePointCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePointTimeStamps = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePointTimeStamps;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePoints = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePoints;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.GetComponent<CirculationBehaviour>().IsPump = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.GetComponent<CirculationBehaviour>().IsPump;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.GetComponent<CirculationBehaviour>().IsDisconnected = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.GetComponent<CirculationBehaviour>().IsDisconnected;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.GetComponent<CirculationBehaviour>().GunshotWoundCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.GetComponent<CirculationBehaviour>().GunshotWoundCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.GetComponent<CirculationBehaviour>().StabWoundCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.GetComponent<CirculationBehaviour>().StabWoundCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.GetComponent<LimbBehaviour>().BruiseCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.GetComponent<LimbBehaviour>().BruiseCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.GetComponent<LimbBehaviour>().Numbness = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.GetComponent<LimbBehaviour>().Numbness;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.GetComponent<LimbBehaviour>().Health = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.GetComponent<LimbBehaviour>().Health / 3f;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.GetComponent<LimbBehaviour>().Health = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.GetComponent<LimbBehaviour>().Health / 3f;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.currentDamagePointCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.currentDamagePointCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePointTimeStamps = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePointTimeStamps;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePoints = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePoints;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.GetComponent<CirculationBehaviour>().IsPump = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.GetComponent<CirculationBehaviour>().IsPump;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.GetComponent<CirculationBehaviour>().IsDisconnected = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.GetComponent<CirculationBehaviour>().IsDisconnected;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.GetComponent<CirculationBehaviour>().GunshotWoundCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.GetComponent<CirculationBehaviour>().GunshotWoundCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.GetComponent<CirculationBehaviour>().StabWoundCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.GetComponent<CirculationBehaviour>().StabWoundCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<LimbBehaviour>().BruiseCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<LimbBehaviour>().BruiseCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<LimbBehaviour>().Numbness = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<LimbBehaviour>().Numbness;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<LimbBehaviour>().Health = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<LimbBehaviour>().Health / 3f;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<LimbBehaviour>().Health = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<LimbBehaviour>().Health / 3f;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.currentDamagePointCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.currentDamagePointCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePointTimeStamps = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePointTimeStamps;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePoints = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePoints;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<CirculationBehaviour>().IsPump = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<CirculationBehaviour>().IsPump;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<CirculationBehaviour>().IsDisconnected = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<CirculationBehaviour>().IsDisconnected;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<CirculationBehaviour>().GunshotWoundCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<CirculationBehaviour>().GunshotWoundCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<CirculationBehaviour>().StabWoundCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<CirculationBehaviour>().StabWoundCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.GetComponent<LimbBehaviour>().BruiseCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.GetComponent<LimbBehaviour>().BruiseCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.GetComponent<LimbBehaviour>().Numbness = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.GetComponent<LimbBehaviour>().Numbness;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.GetComponent<LimbBehaviour>().Health = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.GetComponent<LimbBehaviour>().Health / 3f;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.GetComponent<LimbBehaviour>().Health = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.GetComponent<LimbBehaviour>().Health / 3f;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.currentDamagePointCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.currentDamagePointCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePointTimeStamps = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePointTimeStamps;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePoints = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePoints;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.GetComponent<CirculationBehaviour>().IsPump = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.GetComponent<CirculationBehaviour>().IsPump;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.GetComponent<CirculationBehaviour>().IsDisconnected = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.GetComponent<CirculationBehaviour>().IsDisconnected;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.GetComponent<CirculationBehaviour>().GunshotWoundCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.GetComponent<CirculationBehaviour>().GunshotWoundCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.GetComponent<CirculationBehaviour>().StabWoundCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.GetComponent<CirculationBehaviour>().StabWoundCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<LimbBehaviour>().BruiseCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<LimbBehaviour>().BruiseCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<LimbBehaviour>().Numbness = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<LimbBehaviour>().Numbness;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<LimbBehaviour>().Health = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<LimbBehaviour>().Health / 3f;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<LimbBehaviour>().Health = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<LimbBehaviour>().Health / 3f;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.currentDamagePointCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.currentDamagePointCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePointTimeStamps = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePointTimeStamps;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePoints = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.damagePoints;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<CirculationBehaviour>().IsPump = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<CirculationBehaviour>().IsPump;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<CirculationBehaviour>().IsDisconnected = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<CirculationBehaviour>().IsDisconnected;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<CirculationBehaviour>().GunshotWoundCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<CirculationBehaviour>().GunshotWoundCount;
        User.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<CirculationBehaviour>().StabWoundCount = Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<CirculationBehaviour>().StabWoundCount;
        if (Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[0].IsDismembered)
        {
          User.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
        }
        if (Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[1].IsDismembered)
        {
          User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
        }
        if (Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[2].IsDismembered)
        {
          User.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
        }
        if (Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[3].IsDismembered)
        {
          User.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
        }
        if (Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[4].IsDismembered)
        {
          User.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
        }
        if (Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[5].IsDismembered)
        {
          User.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
        }
        if (Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[6].IsDismembered)
        {
          User.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
        }
        if (Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[7].IsDismembered)
        {
          User.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
        }
        if (Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[8].IsDismembered)
        {
          User.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
        }
        if (Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[9].IsDismembered)
        {
          User.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
        }
        if (Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[10].IsDismembered)
        {
          User.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
        }
        if (Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[11].IsDismembered)
        {
          User.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
        }
        if (Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[12].IsDismembered)
        {
          User.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
        }
        if (Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[13].IsDismembered)
        {
          User.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
        }

        if (User.gameObject.GetComponent<PersonBehaviour>().Limbs[0].IsDismembered && !Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[0].IsDismembered)
        {
          Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
        }

        if (User.gameObject.GetComponent<PersonBehaviour>().Limbs[1].IsDismembered && !Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[1].IsDismembered)
        {
          Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
        }

        if (User.gameObject.GetComponent<PersonBehaviour>().Limbs[2].IsDismembered && !Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[2].IsDismembered)
        {
          Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
        }

        if (User.gameObject.GetComponent<PersonBehaviour>().Limbs[3].IsDismembered && !Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[3].IsDismembered)
        {
          Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
        }

        if (User.gameObject.GetComponent<PersonBehaviour>().Limbs[4].IsDismembered && !Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[4].IsDismembered)
        {
          Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
        }

        if (User.gameObject.GetComponent<PersonBehaviour>().Limbs[5].IsDismembered && !Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[5].IsDismembered)
        {
          Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
        }

        if (User.gameObject.GetComponent<PersonBehaviour>().Limbs[6].IsDismembered && !Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[6].IsDismembered)
        {
          Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
        }

        if (User.gameObject.GetComponent<PersonBehaviour>().Limbs[7].IsDismembered && !Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[7].IsDismembered)
        {
          Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
        }

        if (User.gameObject.GetComponent<PersonBehaviour>().Limbs[8].IsDismembered && !Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[8].IsDismembered)
        {
          Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
        }

        if (User.gameObject.GetComponent<PersonBehaviour>().Limbs[9].IsDismembered && !Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[9].IsDismembered)
        {
          Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
        }

        if (User.gameObject.GetComponent<PersonBehaviour>().Limbs[10].IsDismembered && !Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[10].IsDismembered)
        {
          Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
        }

        if (User.gameObject.GetComponent<PersonBehaviour>().Limbs[11].IsDismembered && !Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[11].IsDismembered)
        {
          Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
        }

        if (User.gameObject.GetComponent<PersonBehaviour>().Limbs[12].IsDismembered && !Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[12].IsDismembered)
        {
          Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
        }

        if (User.gameObject.GetComponent<PersonBehaviour>().Limbs[13].IsDismembered && !Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[13].IsDismembered)
        {
          Stand.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.SendMessage("Slice", SendMessageOptions.DontRequireReceiver);
        }

        }
      }
    }
}
