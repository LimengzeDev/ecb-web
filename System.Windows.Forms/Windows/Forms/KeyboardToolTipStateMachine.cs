using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;

namespace System.Windows.Forms
{
	// Token: 0x020002A1 RID: 673
	internal sealed class KeyboardToolTipStateMachine
	{
		// Token: 0x17000975 RID: 2421
		// (get) Token: 0x0600270E RID: 9998 RVA: 0x000B799A File Offset: 0x000B5B9A
		public static KeyboardToolTipStateMachine Instance
		{
			get
			{
				if (KeyboardToolTipStateMachine.instance == null)
				{
					KeyboardToolTipStateMachine.instance = new KeyboardToolTipStateMachine();
				}
				return KeyboardToolTipStateMachine.instance;
			}
		}

		// Token: 0x0600270F RID: 9999 RVA: 0x000B79B4 File Offset: 0x000B5BB4
		private KeyboardToolTipStateMachine()
		{
			Dictionary<KeyboardToolTipStateMachine.SmTransition, Func<IKeyboardToolTip, ToolTip, KeyboardToolTipStateMachine.SmState>> dictionary = new Dictionary<KeyboardToolTipStateMachine.SmTransition, Func<IKeyboardToolTip, ToolTip, KeyboardToolTipStateMachine.SmState>>();
			KeyboardToolTipStateMachine.SmTransition key = new KeyboardToolTipStateMachine.SmTransition(KeyboardToolTipStateMachine.SmState.Hidden, KeyboardToolTipStateMachine.SmEvent.FocusedTool);
			dictionary[key] = new Func<IKeyboardToolTip, ToolTip, KeyboardToolTipStateMachine.SmState>(this.SetupInitShowTimer);
			KeyboardToolTipStateMachine.SmTransition key2 = new KeyboardToolTipStateMachine.SmTransition(KeyboardToolTipStateMachine.SmState.Hidden, KeyboardToolTipStateMachine.SmEvent.LeftTool);
			dictionary[key2] = new Func<IKeyboardToolTip, ToolTip, KeyboardToolTipStateMachine.SmState>(this.DoNothing);
			KeyboardToolTipStateMachine.SmTransition key3 = new KeyboardToolTipStateMachine.SmTransition(KeyboardToolTipStateMachine.SmState.ReadyForInitShow, KeyboardToolTipStateMachine.SmEvent.FocusedTool);
			dictionary[key3] = new Func<IKeyboardToolTip, ToolTip, KeyboardToolTipStateMachine.SmState>(this.DoNothing);
			KeyboardToolTipStateMachine.SmTransition key4 = new KeyboardToolTipStateMachine.SmTransition(KeyboardToolTipStateMachine.SmState.ReadyForInitShow, KeyboardToolTipStateMachine.SmEvent.LeftTool);
			dictionary[key4] = new Func<IKeyboardToolTip, ToolTip, KeyboardToolTipStateMachine.SmState>(this.ResetFsmToHidden);
			KeyboardToolTipStateMachine.SmTransition key5 = new KeyboardToolTipStateMachine.SmTransition(KeyboardToolTipStateMachine.SmState.ReadyForInitShow, KeyboardToolTipStateMachine.SmEvent.InitialDelayTimerExpired);
			dictionary[key5] = new Func<IKeyboardToolTip, ToolTip, KeyboardToolTipStateMachine.SmState>(this.ShowToolTip);
			KeyboardToolTipStateMachine.SmTransition key6 = new KeyboardToolTipStateMachine.SmTransition(KeyboardToolTipStateMachine.SmState.Shown, KeyboardToolTipStateMachine.SmEvent.FocusedTool);
			dictionary[key6] = new Func<IKeyboardToolTip, ToolTip, KeyboardToolTipStateMachine.SmState>(this.DoNothing);
			KeyboardToolTipStateMachine.SmTransition key7 = new KeyboardToolTipStateMachine.SmTransition(KeyboardToolTipStateMachine.SmState.Shown, KeyboardToolTipStateMachine.SmEvent.LeftTool);
			dictionary[key7] = new Func<IKeyboardToolTip, ToolTip, KeyboardToolTipStateMachine.SmState>(this.HideAndStartWaitingForRefocus);
			KeyboardToolTipStateMachine.SmTransition key8 = new KeyboardToolTipStateMachine.SmTransition(KeyboardToolTipStateMachine.SmState.Shown, KeyboardToolTipStateMachine.SmEvent.AutoPopupDelayTimerExpired);
			dictionary[key8] = new Func<IKeyboardToolTip, ToolTip, KeyboardToolTipStateMachine.SmState>(this.ResetFsmToHidden);
			KeyboardToolTipStateMachine.SmTransition key9 = new KeyboardToolTipStateMachine.SmTransition(KeyboardToolTipStateMachine.SmState.WaitForRefocus, KeyboardToolTipStateMachine.SmEvent.FocusedTool);
			dictionary[key9] = new Func<IKeyboardToolTip, ToolTip, KeyboardToolTipStateMachine.SmState>(this.SetupReshowTimer);
			KeyboardToolTipStateMachine.SmTransition key10 = new KeyboardToolTipStateMachine.SmTransition(KeyboardToolTipStateMachine.SmState.WaitForRefocus, KeyboardToolTipStateMachine.SmEvent.LeftTool);
			dictionary[key10] = new Func<IKeyboardToolTip, ToolTip, KeyboardToolTipStateMachine.SmState>(this.DoNothing);
			KeyboardToolTipStateMachine.SmTransition key11 = new KeyboardToolTipStateMachine.SmTransition(KeyboardToolTipStateMachine.SmState.WaitForRefocus, KeyboardToolTipStateMachine.SmEvent.RefocusWaitDelayExpired);
			dictionary[key11] = new Func<IKeyboardToolTip, ToolTip, KeyboardToolTipStateMachine.SmState>(this.ResetFsmToHidden);
			KeyboardToolTipStateMachine.SmTransition key12 = new KeyboardToolTipStateMachine.SmTransition(KeyboardToolTipStateMachine.SmState.ReadyForReshow, KeyboardToolTipStateMachine.SmEvent.FocusedTool);
			dictionary[key12] = new Func<IKeyboardToolTip, ToolTip, KeyboardToolTipStateMachine.SmState>(this.DoNothing);
			KeyboardToolTipStateMachine.SmTransition key13 = new KeyboardToolTipStateMachine.SmTransition(KeyboardToolTipStateMachine.SmState.ReadyForReshow, KeyboardToolTipStateMachine.SmEvent.LeftTool);
			dictionary[key13] = new Func<IKeyboardToolTip, ToolTip, KeyboardToolTipStateMachine.SmState>(this.StartWaitingForRefocus);
			KeyboardToolTipStateMachine.SmTransition key14 = new KeyboardToolTipStateMachine.SmTransition(KeyboardToolTipStateMachine.SmState.ReadyForReshow, KeyboardToolTipStateMachine.SmEvent.ReshowDelayTimerExpired);
			dictionary[key14] = new Func<IKeyboardToolTip, ToolTip, KeyboardToolTipStateMachine.SmState>(this.ShowToolTip);
			this.transitions = dictionary;
		}

		// Token: 0x06002710 RID: 10000 RVA: 0x000B7B86 File Offset: 0x000B5D86
		public void ResetStateMachine(ToolTip toolTip)
		{
			this.Reset(toolTip);
		}

		// Token: 0x06002711 RID: 10001 RVA: 0x000B7B8F File Offset: 0x000B5D8F
		public void Hook(IKeyboardToolTip tool, ToolTip toolTip)
		{
			if (tool.AllowsToolTip())
			{
				this.StartTracking(tool, toolTip);
				tool.OnHooked(toolTip);
			}
		}

		// Token: 0x06002712 RID: 10002 RVA: 0x000B7BA8 File Offset: 0x000B5DA8
		public void NotifyAboutMouseEnter(IKeyboardToolTip sender)
		{
			if (this.IsToolTracked(sender) && sender.ShowsOwnToolTip())
			{
				this.Reset(null);
			}
		}

		// Token: 0x06002713 RID: 10003 RVA: 0x000B7BC2 File Offset: 0x000B5DC2
		private bool IsToolTracked(IKeyboardToolTip sender)
		{
			return this.toolToTip[sender] != null;
		}

		// Token: 0x06002714 RID: 10004 RVA: 0x000B7BD3 File Offset: 0x000B5DD3
		public void NotifyAboutLostFocus(IKeyboardToolTip sender)
		{
			if (this.IsToolTracked(sender) && sender.ShowsOwnToolTip())
			{
				this.Transit(KeyboardToolTipStateMachine.SmEvent.LeftTool, sender);
				if (this.currentTool == null)
				{
					this.lastFocusedTool.SetTarget(null);
				}
			}
		}

		// Token: 0x06002715 RID: 10005 RVA: 0x000B7C02 File Offset: 0x000B5E02
		public void NotifyAboutGotFocus(IKeyboardToolTip sender)
		{
			if (this.IsToolTracked(sender) && sender.ShowsOwnToolTip() && sender.IsBeingTabbedTo())
			{
				this.Transit(KeyboardToolTipStateMachine.SmEvent.FocusedTool, sender);
				if (this.currentTool == sender)
				{
					this.lastFocusedTool.SetTarget(sender);
				}
			}
		}

		// Token: 0x06002716 RID: 10006 RVA: 0x000B7C3A File Offset: 0x000B5E3A
		public void Unhook(IKeyboardToolTip tool, ToolTip toolTip)
		{
			if (tool.AllowsToolTip())
			{
				this.StopTracking(tool, toolTip);
				tool.OnUnhooked(toolTip);
			}
		}

		// Token: 0x06002717 RID: 10007 RVA: 0x000B7C53 File Offset: 0x000B5E53
		public void NotifyAboutFormDeactivation(ToolTip sender)
		{
			this.OnFormDeactivation(sender);
		}

		// Token: 0x17000976 RID: 2422
		// (get) Token: 0x06002718 RID: 10008 RVA: 0x000B7C5C File Offset: 0x000B5E5C
		internal IKeyboardToolTip LastFocusedTool
		{
			get
			{
				IKeyboardToolTip result;
				if (this.lastFocusedTool.TryGetTarget(out result))
				{
					return result;
				}
				return Control.FromHandleInternal(UnsafeNativeMethods.GetFocus());
			}
		}

		// Token: 0x06002719 RID: 10009 RVA: 0x000B7C84 File Offset: 0x000B5E84
		private KeyboardToolTipStateMachine.SmState HideAndStartWaitingForRefocus(IKeyboardToolTip tool, ToolTip toolTip)
		{
			toolTip.HideToolTip(this.currentTool);
			return this.StartWaitingForRefocus(tool, toolTip);
		}

		// Token: 0x0600271A RID: 10010 RVA: 0x000B7C9C File Offset: 0x000B5E9C
		private KeyboardToolTipStateMachine.SmState StartWaitingForRefocus(IKeyboardToolTip tool, ToolTip toolTip)
		{
			this.ResetTimer();
			this.currentTool = null;
			SendOrPostCallback expirationCallback = null;
			this.refocusDelayExpirationCallback = (expirationCallback = delegate(object toolObject)
			{
				if (this.currentState == KeyboardToolTipStateMachine.SmState.WaitForRefocus && this.refocusDelayExpirationCallback == expirationCallback)
				{
					this.Transit(KeyboardToolTipStateMachine.SmEvent.RefocusWaitDelayExpired, (IKeyboardToolTip)toolObject);
				}
			});
			SynchronizationContext.Current.Post(expirationCallback, tool);
			return KeyboardToolTipStateMachine.SmState.WaitForRefocus;
		}

		// Token: 0x0600271B RID: 10011 RVA: 0x000B7CF8 File Offset: 0x000B5EF8
		private KeyboardToolTipStateMachine.SmState SetupReshowTimer(IKeyboardToolTip tool, ToolTip toolTip)
		{
			this.currentTool = tool;
			this.ResetTimer();
			this.StartTimer(toolTip.GetDelayTime(1), this.GetOneRunTickHandler(delegate(Timer sender)
			{
				this.Transit(KeyboardToolTipStateMachine.SmEvent.ReshowDelayTimerExpired, tool);
			}));
			return KeyboardToolTipStateMachine.SmState.ReadyForReshow;
		}

		// Token: 0x0600271C RID: 10012 RVA: 0x000B7D4C File Offset: 0x000B5F4C
		private KeyboardToolTipStateMachine.SmState ShowToolTip(IKeyboardToolTip tool, ToolTip toolTip)
		{
			string captionForTool = tool.GetCaptionForTool(toolTip);
			int delayTime = toolTip.GetDelayTime(2);
			if (!this.currentTool.IsHoveredWithMouse())
			{
				toolTip.ShowKeyboardToolTip(captionForTool, this.currentTool, delayTime);
			}
			this.StartTimer(delayTime, this.GetOneRunTickHandler(delegate(Timer sender)
			{
				this.Transit(KeyboardToolTipStateMachine.SmEvent.AutoPopupDelayTimerExpired, this.currentTool);
			}));
			return KeyboardToolTipStateMachine.SmState.Shown;
		}

		// Token: 0x0600271D RID: 10013 RVA: 0x000B7D9E File Offset: 0x000B5F9E
		private KeyboardToolTipStateMachine.SmState ResetFsmToHidden(IKeyboardToolTip tool, ToolTip toolTip)
		{
			return this.FullFsmReset();
		}

		// Token: 0x0600271E RID: 10014 RVA: 0x000B7DA6 File Offset: 0x000B5FA6
		private KeyboardToolTipStateMachine.SmState DoNothing(IKeyboardToolTip tool, ToolTip toolTip)
		{
			return this.currentState;
		}

		// Token: 0x0600271F RID: 10015 RVA: 0x000B7DAE File Offset: 0x000B5FAE
		private KeyboardToolTipStateMachine.SmState SetupInitShowTimer(IKeyboardToolTip tool, ToolTip toolTip)
		{
			this.currentTool = tool;
			this.ResetTimer();
			this.StartTimer(toolTip.GetDelayTime(3), this.GetOneRunTickHandler(delegate(Timer sender)
			{
				this.Transit(KeyboardToolTipStateMachine.SmEvent.InitialDelayTimerExpired, this.currentTool);
			}));
			return KeyboardToolTipStateMachine.SmState.ReadyForInitShow;
		}

		// Token: 0x06002720 RID: 10016 RVA: 0x000B7DDD File Offset: 0x000B5FDD
		private void StartTimer(int interval, EventHandler eventHandler)
		{
			this.timer.Interval = interval;
			this.timer.Tick += eventHandler;
			this.timer.Start();
		}

		// Token: 0x06002721 RID: 10017 RVA: 0x000B7E04 File Offset: 0x000B6004
		private EventHandler GetOneRunTickHandler(Action<Timer> handler)
		{
			EventHandler wrapper = null;
			wrapper = delegate(object sender, EventArgs eventArgs)
			{
				this.timer.Stop();
				this.timer.Tick -= wrapper;
				handler(this.timer);
			};
			return wrapper;
		}

		// Token: 0x06002722 RID: 10018 RVA: 0x000B7E44 File Offset: 0x000B6044
		private void Transit(KeyboardToolTipStateMachine.SmEvent @event, IKeyboardToolTip source)
		{
			bool flag = false;
			try
			{
				ToolTip toolTip = this.toolToTip[source];
				if ((this.currentTool == null || this.currentTool.CanShowToolTipsNow()) && toolTip != null)
				{
					Func<IKeyboardToolTip, ToolTip, KeyboardToolTipStateMachine.SmState> func = this.transitions[new KeyboardToolTipStateMachine.SmTransition(this.currentState, @event)];
					this.currentState = func(source, toolTip);
				}
				else
				{
					flag = true;
				}
			}
			catch
			{
				flag = true;
				throw;
			}
			finally
			{
				if (flag)
				{
					this.FullFsmReset();
				}
			}
		}

		// Token: 0x06002723 RID: 10019 RVA: 0x000B7ED0 File Offset: 0x000B60D0
		private KeyboardToolTipStateMachine.SmState FullFsmReset()
		{
			if (this.currentState == KeyboardToolTipStateMachine.SmState.Shown && this.currentTool != null)
			{
				ToolTip toolTip = this.toolToTip[this.currentTool];
				if (toolTip != null)
				{
					toolTip.HideToolTip(this.currentTool);
				}
			}
			this.ResetTimer();
			this.currentTool = null;
			return this.currentState = KeyboardToolTipStateMachine.SmState.Hidden;
		}

		// Token: 0x06002724 RID: 10020 RVA: 0x000B7F26 File Offset: 0x000B6126
		private void ResetTimer()
		{
			this.timer.ClearTimerTickHandlers();
			this.timer.Stop();
		}

		// Token: 0x06002725 RID: 10021 RVA: 0x000B7F3E File Offset: 0x000B613E
		private void Reset(ToolTip toolTipToReset)
		{
			if (toolTipToReset == null || (this.currentTool != null && this.toolToTip[this.currentTool] == toolTipToReset))
			{
				this.FullFsmReset();
			}
		}

		// Token: 0x06002726 RID: 10022 RVA: 0x000B7F66 File Offset: 0x000B6166
		private void StartTracking(IKeyboardToolTip tool, ToolTip toolTip)
		{
			this.toolToTip[tool] = toolTip;
		}

		// Token: 0x06002727 RID: 10023 RVA: 0x000B7F75 File Offset: 0x000B6175
		private void StopTracking(IKeyboardToolTip tool, ToolTip toolTip)
		{
			this.toolToTip.Remove(tool, toolTip);
		}

		// Token: 0x06002728 RID: 10024 RVA: 0x000B7F84 File Offset: 0x000B6184
		private void OnFormDeactivation(ToolTip sender)
		{
			if (this.currentTool != null && this.toolToTip[this.currentTool] == sender)
			{
				this.FullFsmReset();
			}
		}

		// Token: 0x0400107A RID: 4218
		[ThreadStatic]
		private static KeyboardToolTipStateMachine instance;

		// Token: 0x0400107B RID: 4219
		private readonly Dictionary<KeyboardToolTipStateMachine.SmTransition, Func<IKeyboardToolTip, ToolTip, KeyboardToolTipStateMachine.SmState>> transitions;

		// Token: 0x0400107C RID: 4220
		private readonly KeyboardToolTipStateMachine.ToolToTipDictionary toolToTip = new KeyboardToolTipStateMachine.ToolToTipDictionary();

		// Token: 0x0400107D RID: 4221
		private KeyboardToolTipStateMachine.SmState currentState;

		// Token: 0x0400107E RID: 4222
		private IKeyboardToolTip currentTool;

		// Token: 0x0400107F RID: 4223
		private readonly KeyboardToolTipStateMachine.InternalStateMachineTimer timer = new KeyboardToolTipStateMachine.InternalStateMachineTimer();

		// Token: 0x04001080 RID: 4224
		private SendOrPostCallback refocusDelayExpirationCallback;

		// Token: 0x04001081 RID: 4225
		private readonly WeakReference<IKeyboardToolTip> lastFocusedTool = new WeakReference<IKeyboardToolTip>(null);

		// Token: 0x020005F4 RID: 1524
		private enum SmEvent : byte
		{
			// Token: 0x040039CC RID: 14796
			FocusedTool,
			// Token: 0x040039CD RID: 14797
			LeftTool,
			// Token: 0x040039CE RID: 14798
			InitialDelayTimerExpired,
			// Token: 0x040039CF RID: 14799
			ReshowDelayTimerExpired,
			// Token: 0x040039D0 RID: 14800
			AutoPopupDelayTimerExpired,
			// Token: 0x040039D1 RID: 14801
			RefocusWaitDelayExpired
		}

		// Token: 0x020005F5 RID: 1525
		private enum SmState : byte
		{
			// Token: 0x040039D3 RID: 14803
			Hidden,
			// Token: 0x040039D4 RID: 14804
			ReadyForInitShow,
			// Token: 0x040039D5 RID: 14805
			Shown,
			// Token: 0x040039D6 RID: 14806
			ReadyForReshow,
			// Token: 0x040039D7 RID: 14807
			WaitForRefocus
		}

		// Token: 0x020005F6 RID: 1526
		private struct SmTransition : IEquatable<KeyboardToolTipStateMachine.SmTransition>
		{
			// Token: 0x06005BDF RID: 23519 RVA: 0x00180286 File Offset: 0x0017E486
			public SmTransition(KeyboardToolTipStateMachine.SmState currentState, KeyboardToolTipStateMachine.SmEvent @event)
			{
				this.currentState = currentState;
				this.@event = @event;
			}

			// Token: 0x06005BE0 RID: 23520 RVA: 0x00180296 File Offset: 0x0017E496
			public bool Equals(KeyboardToolTipStateMachine.SmTransition other)
			{
				return this.currentState == other.currentState && this.@event == other.@event;
			}

			// Token: 0x06005BE1 RID: 23521 RVA: 0x001802B6 File Offset: 0x0017E4B6
			public override bool Equals(object obj)
			{
				return obj is KeyboardToolTipStateMachine.SmTransition && this.Equals((KeyboardToolTipStateMachine.SmTransition)obj);
			}

			// Token: 0x06005BE2 RID: 23522 RVA: 0x001802CE File Offset: 0x0017E4CE
			public override int GetHashCode()
			{
				return (int)((int)this.currentState << 16 | (KeyboardToolTipStateMachine.SmState)this.@event);
			}

			// Token: 0x040039D8 RID: 14808
			private readonly KeyboardToolTipStateMachine.SmState currentState;

			// Token: 0x040039D9 RID: 14809
			private readonly KeyboardToolTipStateMachine.SmEvent @event;
		}

		// Token: 0x020005F7 RID: 1527
		private sealed class InternalStateMachineTimer : Timer
		{
			// Token: 0x06005BE3 RID: 23523 RVA: 0x001802E0 File Offset: 0x0017E4E0
			public void ClearTimerTickHandlers()
			{
				this.onTimer = null;
			}
		}

		// Token: 0x020005F8 RID: 1528
		private sealed class ToolToTipDictionary
		{
			// Token: 0x17001604 RID: 5636
			public ToolTip this[IKeyboardToolTip tool]
			{
				get
				{
					ToolTip result = null;
					WeakReference<ToolTip> weakReference;
					if (this.table.TryGetValue(tool, out weakReference) && !weakReference.TryGetTarget(out result))
					{
						this.table.Remove(tool);
					}
					return result;
				}
				set
				{
					WeakReference<ToolTip> weakReference;
					if (this.table.TryGetValue(tool, out weakReference))
					{
						weakReference.SetTarget(value);
						return;
					}
					this.table.Add(tool, new WeakReference<ToolTip>(value));
				}
			}

			// Token: 0x06005BE7 RID: 23527 RVA: 0x00180364 File Offset: 0x0017E564
			public void Remove(IKeyboardToolTip tool, ToolTip toolTip)
			{
				WeakReference<ToolTip> weakReference;
				if (this.table.TryGetValue(tool, out weakReference))
				{
					ToolTip toolTip2;
					if (weakReference.TryGetTarget(out toolTip2))
					{
						if (toolTip2 == toolTip)
						{
							this.table.Remove(tool);
							return;
						}
					}
					else
					{
						this.table.Remove(tool);
					}
				}
			}

			// Token: 0x040039DA RID: 14810
			private ConditionalWeakTable<IKeyboardToolTip, WeakReference<ToolTip>> table = new ConditionalWeakTable<IKeyboardToolTip, WeakReference<ToolTip>>();
		}
	}
}
