using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;

using AnyRadiance;
using UnityEngine;

internal class Abs : MonoBehaviour
{
	private int HP = 2000;

	private GameObject _spikeMaster;

	private GameObject _spikeTemplate;

	private GameObject _spikeClone;

	private GameObject _spikeClone2;

	private GameObject _spikeClone3;

	private GameObject _spikeClone4;

	private GameObject _spikeClone5;

	private GameObject _beamsweeper;

	private GameObject _beamsweeper2;

	private GameObject _knight;

	private HealthManager _hm;

	private PlayMakerFSM _attackChoices;

	private PlayMakerFSM _attackCommands;

	private PlayMakerFSM _control;

	private PlayMakerFSM _phaseControl;

	private PlayMakerFSM _spikeMasterControl;

	private PlayMakerFSM _beamsweepercontrol;

	private PlayMakerFSM _beamsweeper2control;

	private PlayMakerFSM _spellControl;

	private int CWRepeats = 0;

	private bool fullSpikesSet = false;

	private bool disableBeamSet = false;

	private bool arena2Set = false;

	private bool onePlatSet = false;

	private bool platSpikesSet = false;

	private const int fullSpikesHealth = 750;

	private const int onePlatHealth = 500;

	private const int platSpikesHealth = 500;

	private const float nailWallDelay = 0.8f;

	private void Awake()
	{
		Log("Added AbsRad MonoBehaviour");
		_hm = base.gameObject.GetComponent<HealthManager>();
		_attackChoices = base.gameObject.LocateMyFSM("Attack Choices");
		_attackCommands = base.gameObject.LocateMyFSM("Attack Commands");
		_control = base.gameObject.LocateMyFSM("Control");
		_phaseControl = base.gameObject.LocateMyFSM("Phase Control");
		_spikeMaster = GameObject.Find("Spike Control");
		_spikeMasterControl = _spikeMaster.LocateMyFSM("Control");
		_spikeTemplate = GameObject.Find("Radiant Spike");
		_beamsweeper = GameObject.Find("Beam Sweeper");
		_beamsweeper2 = Object.Instantiate(_beamsweeper);
		
		_beamsweepercontrol = _beamsweeper.LocateMyFSM("Control");
		_beamsweeper2control = _beamsweeper2.LocateMyFSM("Control");
		_knight = GameObject.Find("Knight");
		_spellControl = _knight.LocateMyFSM("Spell Control");
	}

	private void Start()
	{
		Log("Changing fight variables...");
		_hm.hp += HP;
		_phaseControl.FsmVariables.GetFsmInt("P2 Spike Waves").Value += 2000;
		_phaseControl.FsmVariables.GetFsmInt("P3 A1 Rage").Value += 1000;
		_phaseControl.FsmVariables.GetFsmInt("P4 Stun1").Value += 1000;
		_phaseControl.FsmVariables.GetFsmInt("P5 Acend").Value += 1000;
        _control.GetState("Scream").GetAction<SetHP>(7).hp = 2500;
		_spikeClone = Object.Instantiate(_spikeTemplate);
		_spikeClone.transform.SetPositionX(58f);
		_spikeClone.transform.SetPositionY(153.8f);
		_spikeClone2 = Object.Instantiate(_spikeTemplate);
		_spikeClone2.transform.SetPositionX(57.5f);
		_spikeClone2.transform.SetPositionY(153.8f);
		_spikeClone3 = Object.Instantiate(_spikeTemplate);
		_spikeClone3.transform.SetPositionX(57f);
		_spikeClone3.transform.SetPositionY(153.8f);
		_spikeClone4 = Object.Instantiate(_spikeTemplate);
		_spikeClone4.transform.SetPositionX(58.5f);
		_spikeClone4.transform.SetPositionY(153.8f);
		_spikeClone5 = Object.Instantiate(_spikeTemplate);
		_spikeClone5.transform.SetPositionX(59f);
		_spikeClone5.transform.SetPositionY(153.8f);
		_spikeClone.LocateMyFSM("Control").SendEvent("DOWN");
		_spikeClone2.LocateMyFSM("Control").SendEvent("DOWN");
		_spikeClone3.LocateMyFSM("Control").SendEvent("DOWN");
		_spikeClone4.LocateMyFSM("Control").SendEvent("DOWN");
		_spikeClone5.LocateMyFSM("Control").SendEvent("DOWN");
        _attackCommands.GetState("Orb Antic").GetAction<Wait>(0).time = 1f;
		_attackCommands.GetState("Orb Antic").GetAction<SetIntValue>(1).intValue = 30;
		_attackCommands.GetState("Orb Antic").GetAction<RandomInt>(2).min = 10;
		_attackCommands.GetState("Orb Antic").GetAction<RandomInt>(2).max = 10;
		_attackCommands.GetState("Orb Summon").GetAction<Wait>(2).time = 0.01f;
		_attackCommands.GetState("Orb Pause").GetAction<Wait>(0).time = 0.01f;
		_attackChoices.GetState("Orb Recover").GetAction<Wait>(0).time = 0.01f;
		_attackCommands.GetState("CW Repeat").GetAction<Wait>(0).time = -0.001f;
		_attackCommands.GetState("CCW Repeat").GetAction<Wait>(0).time = -0.01f;
		_attackCommands.GetState("CW Restart").GetAction<FloatAdd>(2).add = 80f;
		_attackCommands.GetState("CCW Restart").GetAction<FloatAdd>(2).add = 80f;
		_attackCommands.GetState("CW Restart").RemoveAction(1);
		_attackCommands.GetState("CCW Restart").RemoveAction(1);
		_attackChoices.GetState("Beam Sweep L").GetAction<Wait>(0).time = 1f;
		_attackChoices.GetState("Beam Sweep R").GetAction<Wait>(0).time = 1f;
		_attackChoices.ChangeTransition("A1 Choice", "BEAM SWEEP R", "Beam Sweep L");
		_attackChoices.ChangeTransition("A2 Choice", "BEAM SWEEP R", "Beam Sweep L 2");
		_attackChoices.GetState("Beam Sweep L 2").GetAction<Wait>(0).time = 1f;
		_attackChoices.GetState("Beam Sweep R 2").GetAction<Wait>(0).time = 1f;
		_attackChoices.GetState("Beam Sweep L 2").GetAction<SendEventByName>(1).sendEvent = "BEAM SWEEP L";
		_attackChoices.GetState("Beam Sweep R 2").GetAction<SendEventByName>(1).sendEvent = "BEAM SWEEP R";
		_attackCommands.GetState("EB 1").GetAction<SendEventByName>(9).delay = 0.5f;
		_attackCommands.GetState("EB 1").GetAction<Wait>(10).time = 0.5f;
		_attackCommands.GetState("EB 2").GetAction<SendEventByName>(9).delay = 0.5f;
		_attackCommands.GetState("EB 2").GetAction<Wait>(10).time = 0.5f;
		_attackCommands.GetState("EB 3").GetAction<SendEventByName>(9).delay = 0.5f;
		_attackCommands.GetState("EB 3").GetAction<Wait>(10).time = 0.5f;
		_attackCommands.GetState("EB 4").GetAction<SendEventByName>(4).delay = 0.5f;
		_attackCommands.GetState("EB 4").GetAction<Wait>(5).time = 0.5f;
		_attackCommands.GetState("EB 5").GetAction<SendEventByName>(5).delay = 0.5f;
		_attackCommands.GetState("EB 5").GetAction<Wait>(6).time = 0.5f;
		_attackCommands.GetState("EB 6").GetAction<SendEventByName>(5).delay = 0.5f;
		_attackCommands.GetState("EB 6").GetAction<Wait>(6).time = 0.5f;
		_attackCommands.GetState("EB 7").GetAction<SendEventByName>(8).delay = 0.5f;
		_attackCommands.GetState("EB 7").GetAction<Wait>(9).time = 0.5f;
		_attackCommands.GetState("EB 8").GetAction<SendEventByName>(8).delay = 0.5f;
		_attackCommands.GetState("EB 8").GetAction<Wait>(9).time = 0.5f;
		_attackCommands.GetState("EB 9").GetAction<SendEventByName>(8).delay = 0.5f;
		_attackCommands.GetState("EB 9").GetAction<Wait>(9).time = 0.5f;
		_attackCommands.GetState("Aim").GetAction<SendEventByName>(10).delay = 0.75f;
		_attackCommands.GetState("Aim").GetAction<Wait>(11).time = 0.75f;
		_attackCommands.GetState("Eb Extra Wait").GetAction<Wait>(0).time = 0.01f;
		_attackChoices.GetState("Nail Top Sweep").GetAction<SendEventByName>(1).delay = 0.01f;
		_attackChoices.GetState("Nail Top Sweep").GetAction<SendEventByName>(2).delay = 0.01f;
		_attackChoices.GetState("Nail Top Sweep").GetAction<SendEventByName>(3).delay = 3.05f;
		_attackChoices.GetState("Nail Top Sweep").GetAction<Wait>(4).time = 1f;
		_control.GetState("Rage Comb").GetAction<Wait>(0).time = 0.01f;
		_attackChoices.GetState("Nail L Sweep").GetAction<SendEventByName>(1).delay = 1.01f;
		_attackChoices.GetState("Nail L Sweep").GetAction<SendEventByName>(1).delay = 2.01f;
		_attackChoices.GetState("Nail L Sweep").GetAction<SendEventByName>(2).delay = 3.01f;
		_attackChoices.GetState("Nail L Sweep").GetAction<Wait>(3).time = 1f;
		_attackChoices.GetState("Nail R Sweep").GetAction<SendEventByName>(1).delay = 1.01f;
		_attackChoices.GetState("Nail R Sweep").GetAction<SendEventByName>(1).delay = 2.01f;
		_attackChoices.GetState("Nail R Sweep").GetAction<SendEventByName>(2).delay = 3.01f;
		_attackChoices.GetState("Nail R Sweep").GetAction<Wait>(3).time = 1f;
		
		Log("fin.");
	}

	private void Update()
	{
		if (_attackCommands.FsmVariables.GetFsmBool("Repeated").Value)
		{
			switch (CWRepeats)
			{
			case 1:
				CWRepeats = 2;
				break;
			case 0:
				CWRepeats = 1;
				_attackCommands.FsmVariables.GetFsmBool("Repeated").Value = false;
				break;
			}
		}
		else if (CWRepeats == 2)
		{
			CWRepeats = 0;
		}
		if (_beamsweepercontrol.ActiveStateName == _beamsweeper2control.ActiveStateName)
		{
			string activeStateName = _beamsweepercontrol.ActiveStateName;
			string text = activeStateName;
			if (text != null)
			{
				if (!(text == "Beam Sweep L"))
				{
					if (text == "Beam Sweep R")
					{
						_beamsweeper2control.ChangeState(GetFsmEventByName(_beamsweeper2control, "BEAM SWEEP L"));
					}
				}
				else
				{
					_beamsweeper2control.ChangeState(GetFsmEventByName(_beamsweeper2control, "BEAM SWEEP R"));
				}
			}
		}
		if (_hm.hp < _phaseControl.FsmVariables.GetFsmInt("P2 Spike Waves").Value - 750 && !fullSpikesSet)
		{
			fullSpikesSet = true;
			_spikeMasterControl.GetState("Spikes Left").GetAction<SendEventByName>(0).sendEvent = "UP";
			_spikeMasterControl.GetState("Spikes Left").GetAction<SendEventByName>(1).sendEvent = "UP";
			_spikeMasterControl.GetState("Spikes Left").GetAction<SendEventByName>(2).sendEvent = "UP";
			_spikeMasterControl.GetState("Spikes Left").GetAction<SendEventByName>(3).sendEvent = "UP";
			_spikeMasterControl.GetState("Spikes Left").GetAction<SendEventByName>(4).sendEvent = "UP";
			_spikeMasterControl.GetState("Spikes Right").GetAction<SendEventByName>(0).sendEvent = "UP";
			_spikeMasterControl.GetState("Spikes Right").GetAction<SendEventByName>(1).sendEvent = "UP";
			_spikeMasterControl.GetState("Spikes Right").GetAction<SendEventByName>(2).sendEvent = "UP";
			_spikeMasterControl.GetState("Spikes Right").GetAction<SendEventByName>(3).sendEvent = "UP";
			_spikeMasterControl.GetState("Spikes Right").GetAction<SendEventByName>(4).sendEvent = "UP";
			_spikeMasterControl.GetState("Wave L").GetAction<SendEventByName>(2).sendEvent = "UP";
			_spikeMasterControl.GetState("Wave L").GetAction<SendEventByName>(3).sendEvent = "UP";
			_spikeMasterControl.GetState("Wave L").GetAction<SendEventByName>(4).sendEvent = "UP";
			_spikeMasterControl.GetState("Wave L").GetAction<SendEventByName>(5).sendEvent = "UP";
			_spikeMasterControl.GetState("Wave L").GetAction<SendEventByName>(6).sendEvent = "UP";
			_spikeMasterControl.GetState("Wave L").GetAction<WaitRandom>(7).timeMin = 0.01f;
			_spikeMasterControl.GetState("Wave L").GetAction<WaitRandom>(7).timeMax = 0.01f;
			_spikeMasterControl.GetState("Wave R").GetAction<SendEventByName>(2).sendEvent = "UP";
			_spikeMasterControl.GetState("Wave R").GetAction<SendEventByName>(3).sendEvent = "UP";
			_spikeMasterControl.GetState("Wave R").GetAction<SendEventByName>(4).sendEvent = "UP";
			_spikeMasterControl.GetState("Wave R").GetAction<SendEventByName>(5).sendEvent = "UP";
			_spikeMasterControl.GetState("Wave R").GetAction<SendEventByName>(6).sendEvent = "UP";
			_spikeMasterControl.GetState("Wave R").GetAction<WaitRandom>(7).timeMin = 0.01f;
			_spikeMasterControl.GetState("Wave R").GetAction<WaitRandom>(7).timeMax = 0.01f;
			_spikeMasterControl.SetState("Spike Waves");
			_attackCommands.GetState("Orb Summon").GetAction<Wait>(2).time = 0.01f;
			_attackCommands.GetState("Orb Antic").GetAction<SetIntValue>(1).intValue = 30;
			_attackCommands.GetState("Orb Antic").GetAction<RandomInt>(2).min = 10;
			_attackCommands.GetState("Orb Antic").GetAction<RandomInt>(2).max = 10;
			_attackCommands.GetState("EB 1").GetAction<SendEventByName>(2).delay = 0.5f;
			_attackCommands.GetState("EB 1").GetAction<SendEventByName>(3).delay = 0.5f;
			_attackCommands.GetState("EB 1").GetAction<SendEventByName>(8).delay = 0.5f;
			_attackCommands.GetState("EB 1").GetAction<SendEventByName>(9).delay = 0.5f;
			_attackCommands.GetState("EB 1").GetAction<Wait>(10).time = 0.01f;
			_attackCommands.GetState("EB 2").GetAction<SendEventByName>(3).delay = 0.5f;
			_attackCommands.GetState("EB 2").GetAction<SendEventByName>(4).delay = 0.5f;
			_attackCommands.GetState("EB 2").GetAction<SendEventByName>(8).delay = 0.5f;
			_attackCommands.GetState("EB 2").GetAction<SendEventByName>(9).delay = 0.5f;
			_attackCommands.GetState("EB 2").GetAction<Wait>(10).time = 0.1f;
			_attackCommands.GetState("EB 3").GetAction<SendEventByName>(3).delay = 0.5f;
			_attackCommands.GetState("EB 3").GetAction<SendEventByName>(4).delay = 0.5f;
			_attackCommands.GetState("EB 3").GetAction<SendEventByName>(8).delay = 0.5f;
			_attackCommands.GetState("EB 3").GetAction<SendEventByName>(9).delay = 0.5f;
			_attackCommands.GetState("EB 3").GetAction<Wait>(10).time = 0.01f;
		}
		if (_hm.hp < _phaseControl.FsmVariables.GetFsmInt("P3 A1 Rage").Value + 30 && !disableBeamSet)
		{
			disableBeamSet = true;
			_attackChoices.GetState("A1 Choice").ChangeTransition("BEAM SWEEP L", "Orb Wait");
			_attackChoices.GetState("A1 Choice").ChangeTransition("BEAM SWEEP R", "Eye Beam Wait");
		}
		if (_attackChoices.FsmVariables.GetFsmInt("Arena").Value == 5 && !arena2Set)
		{
			Modding.Logger.Log("[Ultimatum Radiance] Starting Phase 2");
			arena2Set = true;
			_attackCommands.GetState("Orb Antic").GetAction<SetIntValue>(1).intValue = 30;
			_attackCommands.GetState("Orb Antic").GetAction<RandomInt>(2).min = 10;
			_attackCommands.GetState("Orb Antic").GetAction<RandomInt>(2).max = 10;
			_attackCommands.GetState("Orb Summon").GetAction<Wait>(2).time = 0.01f;
			_beamsweepercontrol.GetState("Beam Sweep L").GetAction<SetPosition>(3).x = 89f;
			_beamsweepercontrol.GetState("Beam Sweep L").GetAction<iTweenMoveBy>(5).vector = new Vector3(0, 0f, 0f);
			_beamsweepercontrol.GetState("Beam Sweep L").GetAction<iTweenMoveBy>(5).time = 3f;
			_beamsweepercontrol.GetState("Beam Sweep R").GetAction<SetPosition>(4).x = 32.6f;
			_beamsweepercontrol.GetState("Beam Sweep R").GetAction<iTweenMoveBy>(6).vector = new Vector3(0, 0f, 0f);
			_beamsweepercontrol.GetState("Beam Sweep R").GetAction<iTweenMoveBy>(6).time = 3f;
			_beamsweeper2control.GetState("Beam Sweep L").GetAction<SetPosition>(2).x = 89f;
			_beamsweeper2control.GetState("Beam Sweep L").GetAction<iTweenMoveBy>(4).vector = new Vector3(0f, 0f, 0f);
			_beamsweeper2control.GetState("Beam Sweep L").GetAction<iTweenMoveBy>(4).time = 3f;
			_beamsweeper2control.GetState("Beam Sweep R").GetAction<SetPosition>(3).x = 32.6f;
			_beamsweeper2control.GetState("Beam Sweep R").GetAction<iTweenMoveBy>(5).vector = new Vector3(0f, 0f, 0f);
			_beamsweeper2control.GetState("Beam Sweep R").GetAction<iTweenMoveBy>(5).time = 3f;
		}
		if (!(base.gameObject.transform.position.y >= 150f))
		{
			return;
		}
		if (_hm.hp < _phaseControl.FsmVariables.GetFsmInt("P5 Acend").Value - 500)
		{
			GameObject.Find("Radiant Plat Small (10)").LocateMyFSM("radiant_plat").ChangeState(GetFsmEventByName(GameObject.Find("Radiant Plat Small (10)").LocateMyFSM("radiant_plat"), "SLOW VANISH"));
			if (!onePlatSet)
			{
				onePlatSet = true;
				Log("Removing upper right platform");
				_attackCommands.GetState("Orb Antic").GetAction<Wait>(0).time = 0.01f;
				_attackCommands.GetState("Orb Antic").GetAction<SetIntValue>(1).intValue = 30;
				_attackCommands.GetState("Orb Antic").GetAction<RandomInt>(2).min = 10;
				_attackCommands.GetState("Orb Antic").GetAction<RandomInt>(2).max = 10;
				_attackCommands.GetState("Orb Summon").GetAction<Wait>(2).time = 0.001f;
				_attackCommands.GetState("Orb Pause").GetAction<Wait>(0).time = 0.01f;
				_attackCommands.GetState("Orb Recover").GetAction<Wait>(0).time = 0.01f;
                _attackCommands.GetState("FinalOrb Pause").GetAction<Wait>(0).time = 0.35f;
            }
		}
		if (_hm.hp < _phaseControl.FsmVariables.GetFsmInt("P5 Acend").Value - 500 - 500)
		{
			_spikeClone.LocateMyFSM("Control").SendEvent("UP");
			_spikeClone2.LocateMyFSM("Control").SendEvent("UP");
			_spikeClone3.LocateMyFSM("Control").SendEvent("UP");
			_spikeClone4.LocateMyFSM("Control").SendEvent("UP");
			_spikeClone5.LocateMyFSM("Control").SendEvent("UP");
			if (!platSpikesSet)
			{
				platSpikesSet = true;
				GameObject.Find("Radiant Plat Small (10)").LocateMyFSM("radiant_plat").ChangeState(GetFsmEventByName(GameObject.Find("Radiant Plat Small (10)").LocateMyFSM("radiant_plat"), "SLOW VANISH"));
			}
		}
	}

	
	
		
		
			
			
	

	private static FsmEvent GetFsmEventByName(PlayMakerFSM fsm, string eventName)
	{
		FsmEvent[] fsmEvents = fsm.FsmEvents;
		foreach (FsmEvent fsmEvent in fsmEvents)
		{
			if (fsmEvent.Name == eventName)
			{
				return fsmEvent;
			}
		}
		return null;
	}

	private static void Log(object obj)
	{
		Modding.Logger.Log("[Ultimatum Radiance] " + obj);
	}
}
