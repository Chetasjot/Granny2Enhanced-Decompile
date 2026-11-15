using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/Heliide.c (Granny 2 Enhanced, IL2CPP x64).
public partial class Heliide
{
		// Hiding inside the helicopter (R to get in/out).
		private void Update()
		{
			if (TimerAgain < MaxAgain) { TimerAgain += Time.deltaTime; ButtonSprite.enabled = false; }
			else ButtonSprite.enabled = true;
			ButtonSprite.sprite = InHeli ? OutSprite : InSprite;
			CrouchHolder crouch = Player.GetComponent<CrouchHolder>();
			if (Near && !StatusPL.IsJumpscared && !StatusPL.Killed && crouch.Starter && !AISlendrina.PlayerCaughtAttention)
			{
				ButtonSprite.gameObject.SetActive(true);
				if (!Input.GetKeyUp(KeyCode.R) || TimerAgain <= .9f || Paused.IsPaused) return;
				if (!InHeli)
				{
					RayP.T_HighlightItem.SetActive(false);
					Player.SetActive(false);
					Player.GetComponent<MobileFPS>().ResetRotation();
					Player.transform.position = PlayerNewPos.position;
					Player.transform.rotation = PlayerNewPos.rotation;
					Canvas.enabled = false;
					TimerAgain = 0;
					Handheld.Head = CamHand;
					CamInside.SetActive(true);
					InHeli = true;
				}
				else
				{
					Player.SetActive(true);
					Handheld.Head = OriginalCam;
					TimerAgain = 0;
					Canvas.enabled = true;
					crouch.StopCrouch();
					CamInside.SetActive(false);
					InHeli = false;
				}
				Audio.Play();
				return;
			}
			ButtonSprite.gameObject.SetActive(false);
		}
		public void DisableDeath()
		{
			Handheld.Head = OriginalCam;
			TimerAgain = 0;
			Canvas.enabled = true;
		}
		public void ExitByForce()
		{
			Player.SetActive(true);
			Handheld.Head = OriginalCam;
			TimerAgain = 0;
			Canvas.enabled = true;
			CamInside.SetActive(false);
		}
		private void OnTriggerEnter(Collider other)
		{
			if (other.gameObject.tag == "Player") Near = true;
		}
		private void OnTriggerExit(Collider other)
		{
			if (other.gameObject.tag == "Player") Near = false;
		}
}
