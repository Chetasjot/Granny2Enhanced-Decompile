using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Ported from Annotated-Pseudocode/ItemRepositionSeed.c (Granny 2 Enhanced, IL2CPP x64).
public partial class ItemRepositionSeed
{
		// Seed system: each item has a named spot under this object; the first item that touches it moves there.
		public void Awake()
		{
			itemMap = new Dictionary<string, (Transform item, string spotName)>();
			itemMap.Add("Pliers", (PDKey, "SpotReposition_PDKey"));
			itemMap.Add("PDKey", (SafeKey, "SpotReposition_SafeKey"));
			itemMap.Add("SafeKey", (WPKey, "SpotReposition_WPKey"));
			itemMap.Add("WPKey", (Gas, "SpotReposition_Gas"));
			itemMap.Add("Gas", (Wrench, "SpotReposition_Wrench"));
			itemMap.Add("Wrench", (HandWheel, "SpotReposition_HandWheel"));
			itemMap.Add("HandWheel", (Handle, "SpotReposition_Handle"));
			itemMap.Add("Handle", (Taser, "SpotReposition_Taser"));
			itemMap.Add("Taser", (DoorLock, "SpotReposition_DoorLock"));
			itemMap.Add("DoorLock", (BoatKey, "SpotReposition_BoatKey"));
			itemMap.Add("BoatKey", (SparkPlug, "SpotReposition_SparkPlug"));
			itemMap.Add("SparkPlug", (BoatWheel, "SpotReposition_BoatWheel"));
			itemMap.Add("BoatWheel", (GlassFuse, "SpotReposition_GlassFuse"));
			itemMap.Add("Fuse", (HeliKey, "SpotReposition_HeliKey"));
			itemMap.Add("HeliKey", (DuctTape, "SpotReposition_DuctTape"));
			itemMap.Add("DuctTape", (Manual, "SpotReposition_Manual"));
			itemMap.Add("HeliManual", (SecKey, "SpotReposition_SecKey"));
			itemMap.Add("SecKey", (Crowbar, "SpotReposition_Crowbar"));
			itemMap.Add("CrowBar", (EXLock, "SpotReposition_EXLock"));
			itemMap.Add("EXLock", (Shovel, "SpotReposition_Shovel"));
			itemMap.Add("Shovel", (Wheels, "SpotReposition_Wheels"));
			itemMap.Add("Wheels", (Lever, "SpotReposition_Lever"));
			itemMap.Add("Lever", (Glove, "SpotReposition_Glove"));
		}
		public void OnTriggerEnter(Collider other)
		{
			if (other.gameObject.layer != LayerMask.NameToLayer("Item") || RepositionedItem) return;
			ItemSeedData data = other.GetComponent<ItemSeedData>();
			if (data == null) return;
			if (itemMap.TryGetValue(data.itemName, out var entry))
			{
				Transform spot = FindChildByName(transform, entry.spotName);
				if (spot != null && entry.item != null)
				{
					entry.item.position = spot.position;
					if (data.itemName == "Taser")
					{
						// The taser's dart comes along to its own spot.
						entry.item.rotation = spot.rotation;
						TaserArrow.parent = null;
						Transform arrowSpot = FindChildByName(transform, "SpotReposition_TaserArrow");
						TaserArrow.position = arrowSpot.position;
						TaserArrow.rotation = arrowSpot.rotation;
					}
					else entry.item.rotation = spot.rotation;
					RepositionedItem = true;
				}
			}
			if (Rigid) other.GetComponent<Rigidbody>().isKinematic = false;
		}
		public Transform FindChildByName(Transform parent, string name)
		{
			foreach (Transform child in parent) if (child.name == name) return child;
			return null;
		}
}
