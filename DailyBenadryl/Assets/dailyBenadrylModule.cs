using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using KModkit;
using Rnd = UnityEngine.Random;
using Math = ExMath;

public class dailyBenadrylModule : MonoBehaviour {

   public KMBombInfo Bomb;
   public KMAudio Audio;

   public BenadyrlData BD;

   public KMSelectable[] ArrowButtons;
   public KMSelectable SubmitButton;
   public TextMesh DayInput;
   public SpriteRenderer BenadrylImage;

   static int ModuleIdCounter = 1;
   int ModuleId;
   private bool ModuleSolved;

   int[] PossibleDays = {239, 280, 305};
   int ChosenDay = 0;

   int CurrentInput = 1;

   void Awake () { //Avoid doing calculations in here regarding edgework. Just use this for setting up buttons for simplicity.
      ModuleId = ModuleIdCounter++;
      GetComponent<KMBombModule>().OnActivate += Activate;
      
      ArrowButtons[0].OnInteract += delegate () { arrowPress(ArrowButtons[0], -100); return false; };
      ArrowButtons[1].OnInteract += delegate () { arrowPress(ArrowButtons[1], -10); return false; };
      ArrowButtons[2].OnInteract += delegate () { arrowPress(ArrowButtons[2], -1); return false; };
      ArrowButtons[3].OnInteract += delegate () { arrowPress(ArrowButtons[3], 1); return false; };
      ArrowButtons[4].OnInteract += delegate () { arrowPress(ArrowButtons[4], 10); return false; };
      ArrowButtons[5].OnInteract += delegate () { arrowPress(ArrowButtons[5], 100); return false; };

      SubmitButton.OnInteract += delegate () { submit(SubmitButton); return false; };

   }

   void OnDestroy () { //Shit you need to do when the bomb ends
      
   }

   void Activate () { //Shit that should happen when the bomb arrives (factory)/Lights turn on

   }

   void arrowPress (KMSelectable button, int value) {
      button.AddInteractionPunch();
      Audio.PlayGameSoundAtTransform(KMSoundOverride.SoundEffect.ButtonPress, button.transform);
      if (ModuleSolved) {
         return;
      }
      CurrentInput += value;
      if (CurrentInput <= 0) {
         CurrentInput = 999 + CurrentInput;
      } else if (CurrentInput > 999) {
         CurrentInput = (CurrentInput % 999);
      }
      DayInput.text = CurrentInput.ToString();
   }

   void submit (KMSelectable button) {
      button.AddInteractionPunch();
      Audio.PlayGameSoundAtTransform(KMSoundOverride.SoundEffect.ButtonPress, button.transform);
      if (ModuleSolved) {
         return;
      }
      Debug.LogFormat("[Daily Benadryl #{0}] Submitted day is {1}.", ModuleId, CurrentInput);
      if (CurrentInput == ChosenDay) {
         Solve();
         ModuleSolved = true;
      } else {
         Strike();
      }
   }

   void Start () { //Shit that you calculate, usually a majority if not all of the module
      int chooseIndex = Rnd.Range(0, BD.days.Length);

      ChosenDay = BD.days[chooseIndex];
      Debug.LogFormat("[Daily Benadryl #{0}] Index selected for use is {1}, The chosen day is {2}.", ModuleId, chooseIndex, ChosenDay);

      Sprite ChosenImage = BD.images[chooseIndex];
      if (ChosenImage != null)
      {
         BenadrylImage.sprite = ChosenImage;
      }
      else
      {
         Debug.LogError("Sprite not found: " + ChosenDay.ToString());
      }
   }

   void Update () { //Shit that happens at any point after initialization

   }

   void Solve () {
      GetComponent<KMBombModule>().HandlePass();
   }

   void Strike () {
      GetComponent<KMBombModule>().HandleStrike();
   }

#pragma warning disable 414
   private readonly string TwitchHelpMessage = @"Use !{0} to do something.";
#pragma warning restore 414

   IEnumerator ProcessTwitchCommand (string Command) {
      yield return null;
   }

   IEnumerator TwitchHandleForcedSolve () {
      yield return null;
   }
}
