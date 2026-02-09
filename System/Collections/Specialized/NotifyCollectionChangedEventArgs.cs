using System;
using System.Runtime.CompilerServices;

namespace System.Collections.Specialized
{
	// Token: 0x020003B1 RID: 945
	[TypeForwardedFrom("WindowsBase, Version=3.0.0.0, Culture=Neutral, PublicKeyToken=31bf3856ad364e35")]
	[__DynamicallyInvokable]
	public class NotifyCollectionChangedEventArgs : EventArgs
	{
		// Token: 0x06002368 RID: 9064 RVA: 0x000A7730 File Offset: 0x000A5930
		[__DynamicallyInvokable]
		public NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action)
		{
			if (action != NotifyCollectionChangedAction.Reset)
			{
				throw new ArgumentException(SR.GetString("WrongActionForCtor", new object[]
				{
					NotifyCollectionChangedAction.Reset
				}), "action");
			}
			this.InitializeAdd(action, null, -1);
		}

		// Token: 0x06002369 RID: 9065 RVA: 0x000A7784 File Offset: 0x000A5984
		[__DynamicallyInvokable]
		public NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, object changedItem)
		{
			if (action != NotifyCollectionChangedAction.Add && action != NotifyCollectionChangedAction.Remove && action != NotifyCollectionChangedAction.Reset)
			{
				throw new ArgumentException(SR.GetString("MustBeResetAddOrRemoveActionForCtor"), "action");
			}
			if (action != NotifyCollectionChangedAction.Reset)
			{
				this.InitializeAddOrRemove(action, new object[]
				{
					changedItem
				}, -1);
				return;
			}
			if (changedItem != null)
			{
				throw new ArgumentException(SR.GetString("ResetActionRequiresNullItem"), "action");
			}
			this.InitializeAdd(action, null, -1);
		}

		// Token: 0x0600236A RID: 9066 RVA: 0x000A7800 File Offset: 0x000A5A00
		[__DynamicallyInvokable]
		public NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, object changedItem, int index)
		{
			if (action != NotifyCollectionChangedAction.Add && action != NotifyCollectionChangedAction.Remove && action != NotifyCollectionChangedAction.Reset)
			{
				throw new ArgumentException(SR.GetString("MustBeResetAddOrRemoveActionForCtor"), "action");
			}
			if (action != NotifyCollectionChangedAction.Reset)
			{
				this.InitializeAddOrRemove(action, new object[]
				{
					changedItem
				}, index);
				return;
			}
			if (changedItem != null)
			{
				throw new ArgumentException(SR.GetString("ResetActionRequiresNullItem"), "action");
			}
			if (index != -1)
			{
				throw new ArgumentException(SR.GetString("ResetActionRequiresIndexMinus1"), "action");
			}
			this.InitializeAdd(action, null, -1);
		}

		// Token: 0x0600236B RID: 9067 RVA: 0x000A7894 File Offset: 0x000A5A94
		[__DynamicallyInvokable]
		public NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, IList changedItems)
		{
			if (action != NotifyCollectionChangedAction.Add && action != NotifyCollectionChangedAction.Remove && action != NotifyCollectionChangedAction.Reset)
			{
				throw new ArgumentException(SR.GetString("MustBeResetAddOrRemoveActionForCtor"), "action");
			}
			if (action == NotifyCollectionChangedAction.Reset)
			{
				if (changedItems != null)
				{
					throw new ArgumentException(SR.GetString("ResetActionRequiresNullItem"), "action");
				}
				this.InitializeAdd(action, null, -1);
				return;
			}
			else
			{
				if (changedItems == null)
				{
					throw new ArgumentNullException("changedItems");
				}
				this.InitializeAddOrRemove(action, changedItems, -1);
				return;
			}
		}

		// Token: 0x0600236C RID: 9068 RVA: 0x000A7914 File Offset: 0x000A5B14
		[__DynamicallyInvokable]
		public NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, IList changedItems, int startingIndex)
		{
			if (action != NotifyCollectionChangedAction.Add && action != NotifyCollectionChangedAction.Remove && action != NotifyCollectionChangedAction.Reset)
			{
				throw new ArgumentException(SR.GetString("MustBeResetAddOrRemoveActionForCtor"), "action");
			}
			if (action == NotifyCollectionChangedAction.Reset)
			{
				if (changedItems != null)
				{
					throw new ArgumentException(SR.GetString("ResetActionRequiresNullItem"), "action");
				}
				if (startingIndex != -1)
				{
					throw new ArgumentException(SR.GetString("ResetActionRequiresIndexMinus1"), "action");
				}
				this.InitializeAdd(action, null, -1);
				return;
			}
			else
			{
				if (changedItems == null)
				{
					throw new ArgumentNullException("changedItems");
				}
				if (startingIndex < -1)
				{
					throw new ArgumentException(SR.GetString("IndexCannotBeNegative"), "startingIndex");
				}
				this.InitializeAddOrRemove(action, changedItems, startingIndex);
				return;
			}
		}

		// Token: 0x0600236D RID: 9069 RVA: 0x000A79C4 File Offset: 0x000A5BC4
		[__DynamicallyInvokable]
		public NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, object newItem, object oldItem)
		{
			if (action != NotifyCollectionChangedAction.Replace)
			{
				throw new ArgumentException(SR.GetString("WrongActionForCtor", new object[]
				{
					NotifyCollectionChangedAction.Replace
				}), "action");
			}
			this.InitializeMoveOrReplace(action, new object[]
			{
				newItem
			}, new object[]
			{
				oldItem
			}, -1, -1);
		}

		// Token: 0x0600236E RID: 9070 RVA: 0x000A7A2C File Offset: 0x000A5C2C
		[__DynamicallyInvokable]
		public NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, object newItem, object oldItem, int index)
		{
			if (action != NotifyCollectionChangedAction.Replace)
			{
				throw new ArgumentException(SR.GetString("WrongActionForCtor", new object[]
				{
					NotifyCollectionChangedAction.Replace
				}), "action");
			}
			this.InitializeMoveOrReplace(action, new object[]
			{
				newItem
			}, new object[]
			{
				oldItem
			}, index, index);
		}

		// Token: 0x0600236F RID: 9071 RVA: 0x000A7A98 File Offset: 0x000A5C98
		[__DynamicallyInvokable]
		public NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, IList newItems, IList oldItems)
		{
			if (action != NotifyCollectionChangedAction.Replace)
			{
				throw new ArgumentException(SR.GetString("WrongActionForCtor", new object[]
				{
					NotifyCollectionChangedAction.Replace
				}), "action");
			}
			if (newItems == null)
			{
				throw new ArgumentNullException("newItems");
			}
			if (oldItems == null)
			{
				throw new ArgumentNullException("oldItems");
			}
			this.InitializeMoveOrReplace(action, newItems, oldItems, -1, -1);
		}

		// Token: 0x06002370 RID: 9072 RVA: 0x000A7B08 File Offset: 0x000A5D08
		[__DynamicallyInvokable]
		public NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, IList newItems, IList oldItems, int startingIndex)
		{
			if (action != NotifyCollectionChangedAction.Replace)
			{
				throw new ArgumentException(SR.GetString("WrongActionForCtor", new object[]
				{
					NotifyCollectionChangedAction.Replace
				}), "action");
			}
			if (newItems == null)
			{
				throw new ArgumentNullException("newItems");
			}
			if (oldItems == null)
			{
				throw new ArgumentNullException("oldItems");
			}
			this.InitializeMoveOrReplace(action, newItems, oldItems, startingIndex, startingIndex);
		}

		// Token: 0x06002371 RID: 9073 RVA: 0x000A7B7C File Offset: 0x000A5D7C
		[__DynamicallyInvokable]
		public NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, object changedItem, int index, int oldIndex)
		{
			if (action != NotifyCollectionChangedAction.Move)
			{
				throw new ArgumentException(SR.GetString("WrongActionForCtor", new object[]
				{
					NotifyCollectionChangedAction.Move
				}), "action");
			}
			if (index < 0)
			{
				throw new ArgumentException(SR.GetString("IndexCannotBeNegative"), "index");
			}
			object[] array = new object[]
			{
				changedItem
			};
			this.InitializeMoveOrReplace(action, array, array, index, oldIndex);
		}

		// Token: 0x06002372 RID: 9074 RVA: 0x000A7BF8 File Offset: 0x000A5DF8
		[__DynamicallyInvokable]
		public NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, IList changedItems, int index, int oldIndex)
		{
			if (action != NotifyCollectionChangedAction.Move)
			{
				throw new ArgumentException(SR.GetString("WrongActionForCtor", new object[]
				{
					NotifyCollectionChangedAction.Move
				}), "action");
			}
			if (index < 0)
			{
				throw new ArgumentException(SR.GetString("IndexCannotBeNegative"), "index");
			}
			this.InitializeMoveOrReplace(action, changedItems, changedItems, index, oldIndex);
		}

		// Token: 0x06002373 RID: 9075 RVA: 0x000A7C68 File Offset: 0x000A5E68
		internal NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, IList newItems, IList oldItems, int newIndex, int oldIndex)
		{
			this._action = action;
			this._newItems = ((newItems == null) ? null : ArrayList.ReadOnly(newItems));
			this._oldItems = ((oldItems == null) ? null : ArrayList.ReadOnly(oldItems));
			this._newStartingIndex = newIndex;
			this._oldStartingIndex = oldIndex;
		}

		// Token: 0x06002374 RID: 9076 RVA: 0x000A7CC4 File Offset: 0x000A5EC4
		private void InitializeAddOrRemove(NotifyCollectionChangedAction action, IList changedItems, int startingIndex)
		{
			if (action == NotifyCollectionChangedAction.Add)
			{
				this.InitializeAdd(action, changedItems, startingIndex);
				return;
			}
			if (action == NotifyCollectionChangedAction.Remove)
			{
				this.InitializeRemove(action, changedItems, startingIndex);
			}
		}

		// Token: 0x06002375 RID: 9077 RVA: 0x000A7CE0 File Offset: 0x000A5EE0
		private void InitializeAdd(NotifyCollectionChangedAction action, IList newItems, int newStartingIndex)
		{
			this._action = action;
			this._newItems = ((newItems == null) ? null : ArrayList.ReadOnly(newItems));
			this._newStartingIndex = newStartingIndex;
		}

		// Token: 0x06002376 RID: 9078 RVA: 0x000A7D02 File Offset: 0x000A5F02
		private void InitializeRemove(NotifyCollectionChangedAction action, IList oldItems, int oldStartingIndex)
		{
			this._action = action;
			this._oldItems = ((oldItems == null) ? null : ArrayList.ReadOnly(oldItems));
			this._oldStartingIndex = oldStartingIndex;
		}

		// Token: 0x06002377 RID: 9079 RVA: 0x000A7D24 File Offset: 0x000A5F24
		private void InitializeMoveOrReplace(NotifyCollectionChangedAction action, IList newItems, IList oldItems, int startingIndex, int oldStartingIndex)
		{
			this.InitializeAdd(action, newItems, startingIndex);
			this.InitializeRemove(action, oldItems, oldStartingIndex);
		}

		// Token: 0x170008F2 RID: 2290
		// (get) Token: 0x06002378 RID: 9080 RVA: 0x000A7D3A File Offset: 0x000A5F3A
		[__DynamicallyInvokable]
		public NotifyCollectionChangedAction Action
		{
			[__DynamicallyInvokable]
			get
			{
				return this._action;
			}
		}

		// Token: 0x170008F3 RID: 2291
		// (get) Token: 0x06002379 RID: 9081 RVA: 0x000A7D42 File Offset: 0x000A5F42
		[__DynamicallyInvokable]
		public IList NewItems
		{
			[__DynamicallyInvokable]
			get
			{
				return this._newItems;
			}
		}

		// Token: 0x170008F4 RID: 2292
		// (get) Token: 0x0600237A RID: 9082 RVA: 0x000A7D4A File Offset: 0x000A5F4A
		[__DynamicallyInvokable]
		public IList OldItems
		{
			[__DynamicallyInvokable]
			get
			{
				return this._oldItems;
			}
		}

		// Token: 0x170008F5 RID: 2293
		// (get) Token: 0x0600237B RID: 9083 RVA: 0x000A7D52 File Offset: 0x000A5F52
		[__DynamicallyInvokable]
		public int NewStartingIndex
		{
			[__DynamicallyInvokable]
			get
			{
				return this._newStartingIndex;
			}
		}

		// Token: 0x170008F6 RID: 2294
		// (get) Token: 0x0600237C RID: 9084 RVA: 0x000A7D5A File Offset: 0x000A5F5A
		[__DynamicallyInvokable]
		public int OldStartingIndex
		{
			[__DynamicallyInvokable]
			get
			{
				return this._oldStartingIndex;
			}
		}

		// Token: 0x04001FC3 RID: 8131
		private NotifyCollectionChangedAction _action;

		// Token: 0x04001FC4 RID: 8132
		private IList _newItems;

		// Token: 0x04001FC5 RID: 8133
		private IList _oldItems;

		// Token: 0x04001FC6 RID: 8134
		private int _newStartingIndex = -1;

		// Token: 0x04001FC7 RID: 8135
		private int _oldStartingIndex = -1;
	}
}
