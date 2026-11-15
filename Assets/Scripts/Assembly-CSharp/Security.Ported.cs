using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Diagnostics;
using System.Runtime.CompilerServices;

// Ported from Annotated-Pseudocode/Security.c (Granny 2 Enhanced, IL2CPP x64).
public partial class Security
{
		// The security room: five cameras take 10-second turns (screens follow); after the fifth the system switches off.
		private void Update()
		{
			CameraAnimated[] cams = { CM1, CM2, CM3, CM4, CM5 };
			GameObject[] screens = { Screen1, Screen2, Screen3, Screen4, Screen5 };
			if (!Running)
			{
				foreach (CameraAnimated cam in cams) cam.ActiveCamera = false;
				foreach (GameObject screen in screens) screen.SetActive(false);
				return;
			}
			int active = CurrentTimer <= 10f ? 0 : CurrentTimer <= 20f ? 1 : CurrentTimer <= 30f ? 2 : CurrentTimer <= 40f ? 3 : CurrentTimer <= 50f ? 4 : -1;
			if (active >= 0)
			{
				for (int i = 0; i < 5; i++) cams[i].ActiveCamera = i == active;
				for (int i = 0; i < 5; i++) screens[i].SetActive(i == active);
			}
			else if (CurrentTimer <= 60f)
			{
				Running = false;
				ButtonSwitcher.Play("camSwitchDown");
			}
			CurrentTimer += Time.deltaTime;
		}
		public void StartTheProcess()
		{
			CurrentTimer = 0;
			Running = true;
			ButtonSwitcher.Play("camSwitchUp");
		}
		// Skip to the next camera.
		public void SwitchCamera()
		{
			if (CurrentTimer <= 10f) CurrentTimer = 10f;
			else if (CurrentTimer <= 20f) CurrentTimer = 20f;
			else if (CurrentTimer <= 30f) CurrentTimer = 30f;
			else if (CurrentTimer <= 40f) CurrentTimer = 40f;
			else if (CurrentTimer <= 50f) CurrentTimer = 0f;
		}
		public void EndProcessCaught()
		{
			EndProcessing = true;
			StartCoroutine(TimerEndCamProcess());
		}
		private IEnumerator TimerEndCamProcess()
		{
			yield return new WaitForSeconds(5f);
			foreach (CameraAnimated cam in new[] { CM1, CM2, CM3, CM4, CM5 }) { cam.CaughtCam = false; cam.ActiveCamera = false; }
			EndProcessing = false;
			CurrentTimer = 0;
			ButtonSwitcher.Play("camSwitchDown");
		}
}
