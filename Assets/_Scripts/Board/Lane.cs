using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Lane : MonoBehaviour
{
    [SerializeField] private LaneSlot frontSlot;
    [SerializeField] private LaneSlot backSlot;
    [SerializeField] private float shiftCooldown = 5;
    [Space]
    [SerializeField] private Image cooldownBar;
    [SerializeField] private GameObject lockedOverlay;
    [SerializeField] private GameObject overlay;
    [SerializeField] private AudioPlayer audioPlayer;

    private bool shifting;
    private bool shiftLocked;
    private float timer;
    
    
    private void Start()
    {
        frontSlot.OnShiftDone.Enlist(FinishShift);
    }

    private void FinishShift()
    {
        var frontChicken = frontSlot.Chicken;
        var backChicken = backSlot.Chicken;
        
        frontSlot.ReceiveChicken(backChicken);
        backSlot.ReceiveChicken(frontChicken);
    }

    public void DoShift()
    {
        var canShift = shifting;
        
        if(canShift || shiftLocked)
            return;
        
        frontSlot.ShiftChicken();
        backSlot.ShiftChicken();
        
        audioPlayer.Play();

        shifting = true;
    }

    public void Unlock()
    {
        frontSlot.Locked = false;
        backSlot.Locked = false;
        overlay.SetActive(false);
    }

    private void Update()
    {
        if(!shifting)
            return;
        
        timer += Time.deltaTime;
        cooldownBar.fillAmount = 1 - timer / shiftCooldown;

        if (timer >= shiftCooldown)
        {
            shifting = false;
            timer = 0;
        }
    }

    public void SetShiftLocked(bool locked)
    {
        shiftLocked = locked;
        lockedOverlay.SetActive(locked);
    }
}
