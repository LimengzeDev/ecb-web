using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;
using System.Reflection;
using System.Web.UI;
using Microsoft.Web.UI.WebControls.Design;

namespace Microsoft.Web.UI.WebControls
{
	// Token: 0x0200000F RID: 15
	[Editor(typeof(ItemCollectionEditor), typeof(UITypeEditor))]
	public abstract class BaseChildNodeCollection : CollectionBase, ICloneable, IStateManager
	{
		// Token: 0x060000A6 RID: 166 RVA: 0x00003F7C File Offset: 0x00002F7C
		public virtual object Clone()
		{
			BaseChildNodeCollection baseChildNodeCollection = (BaseChildNodeCollection)Activator.CreateInstance(base.GetType(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.CreateInstance, null, null, null);
			foreach (object obj in base.List)
			{
				BaseChildNode baseChildNode = (BaseChildNode)obj;
				baseChildNodeCollection.List.Add(baseChildNode.Clone());
			}
			baseChildNodeCollection._Tracking = this._Tracking;
			baseChildNodeCollection._Reloading = this._Reloading;
			baseChildNodeCollection._Actions.Clear();
			foreach (object obj2 in this._Actions)
			{
				BaseChildNodeCollection.Action action = (BaseChildNodeCollection.Action)obj2;
				baseChildNodeCollection._Actions.Add(action.Clone());
			}
			return baseChildNodeCollection;
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x00004090 File Offset: 0x00003090
		private ArrayList Actions
		{
			get
			{
				return this._Actions;
			}
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x000040A4 File Offset: 0x000030A4
		protected override void OnClear()
		{
			bool flag = base.Count > 0;
			base.OnClear();
			if (flag && ((IStateManager)this).IsTrackingViewState)
			{
				this.Actions.Clear();
				BaseChildNodeCollection.Action action = new BaseChildNodeCollection.Action();
				action.ActionType = BaseChildNodeCollection.ActionType.Clear;
				this.Actions.Add(action);
			}
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x000040F4 File Offset: 0x000030F4
		internal virtual void SetViewStateDirty()
		{
			if (!((IStateManager)this).IsTrackingViewState)
			{
				((IStateManager)this).TrackViewState();
			}
			this.Actions.Clear();
			BaseChildNodeCollection.Action action = new BaseChildNodeCollection.Action();
			action.ActionType = BaseChildNodeCollection.ActionType.Clear;
			this.Actions.Add(action);
			for (int i = 0; i < base.Count; i++)
			{
				BaseChildNode baseChildNode = (BaseChildNode)base.List[i];
				action = new BaseChildNodeCollection.Action();
				action.ActionType = BaseChildNodeCollection.ActionType.Insert;
				action.Index = i;
				action.NodeType = baseChildNode.GetType().FullName;
				this.Actions.Add(action);
				baseChildNode.SetViewStateDirty();
			}
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00004190 File Offset: 0x00003190
		protected override void OnRemove(int index, object value)
		{
			base.OnRemove(index, value);
			if (((IStateManager)this).IsTrackingViewState)
			{
				BaseChildNodeCollection.Action action = new BaseChildNodeCollection.Action();
				action.ActionType = BaseChildNodeCollection.ActionType.Remove;
				action.Index = index;
				this.Actions.Add(action);
			}
		}

		// Token: 0x060000AB RID: 171 RVA: 0x000041D0 File Offset: 0x000031D0
		protected override void OnInsert(int index, object value)
		{
			base.OnInsert(index, value);
			if (((IStateManager)this).IsTrackingViewState)
			{
				BaseChildNodeCollection.Action action = new BaseChildNodeCollection.Action();
				action.ActionType = BaseChildNodeCollection.ActionType.Insert;
				action.Index = index;
				action.NodeType = value.GetType().AssemblyQualifiedName;
				this.Actions.Add(action);
				((IStateManager)value).TrackViewState();
				((BaseChildNode)value).SetViewStateDirty();
			}
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00004238 File Offset: 0x00003238
		protected override void OnSet(int index, object oldValue, object newValue)
		{
			base.OnSet(index, oldValue, newValue);
			if (((IStateManager)this).IsTrackingViewState && !oldValue.GetType().Equals(newValue.GetType()))
			{
				BaseChildNodeCollection.Action action = new BaseChildNodeCollection.Action();
				action.ActionType = BaseChildNodeCollection.ActionType.Remove;
				action.Index = index;
				this.Actions.Add(action);
				action = new BaseChildNodeCollection.Action();
				action.ActionType = BaseChildNodeCollection.ActionType.Insert;
				action.Index = index;
				action.NodeType = newValue.GetType().FullName;
				this.Actions.Add(action);
				((IStateManager)newValue).TrackViewState();
				((BaseChildNode)newValue).SetViewStateDirty();
			}
		}

		// Token: 0x060000AD RID: 173 RVA: 0x000042D4 File Offset: 0x000032D4
		private void RedoInsert(int index, string nodeTypeName)
		{
			try
			{
				Type type = Type.GetType(nodeTypeName);
				if (type != null)
				{
					object obj = Activator.CreateInstance(type, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.CreateInstance, null, null, null);
					if (obj != null && obj is BaseChildNode)
					{
						base.List.Insert(index, obj);
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00004334 File Offset: 0x00003334
		bool IStateManager.get_IsTrackingViewState()
		{
			return this._Tracking;
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x060000AF RID: 175 RVA: 0x00004348 File Offset: 0x00003348
		internal bool Reloading
		{
			get
			{
				return this._Reloading;
			}
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x0000435C File Offset: 0x0000335C
		void IStateManager.LoadViewState(object state)
		{
			if (state == null)
			{
				return;
			}
			object[] array = (object[])state;
			if (array[0] != null)
			{
				this._Reloading = true;
				object[] array2 = (object[])array[0];
				ArrayList arrayList = new ArrayList();
				foreach (object stateObj in array2)
				{
					BaseChildNodeCollection.Action action = new BaseChildNodeCollection.Action();
					action.Load(stateObj);
					arrayList.Add(action);
					switch (action.ActionType)
					{
					case BaseChildNodeCollection.ActionType.Clear:
						base.List.Clear();
						break;
					case BaseChildNodeCollection.ActionType.Insert:
						this.RedoInsert(action.Index, action.NodeType);
						break;
					case BaseChildNodeCollection.ActionType.Remove:
						base.List.RemoveAt(action.Index);
						break;
					}
				}
				this._Actions = arrayList;
				this._Reloading = false;
			}
			if (array[1] != null)
			{
				object[] array4 = (object[])array[1];
				ArrayList arrayList2 = (ArrayList)array4[0];
				ArrayList arrayList3 = (ArrayList)array4[1];
				for (int j = 0; j < arrayList2.Count; j++)
				{
					((IStateManager)base.List[(int)arrayList2[j]]).LoadViewState(arrayList3[j]);
				}
			}
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00004490 File Offset: 0x00003490
		object IStateManager.SaveViewState()
		{
			object[] array = new object[2];
			if (this.Actions.Count > 0)
			{
				object[] array2 = new object[checked((uint)this.Actions.Count)];
				for (int i = 0; i < this.Actions.Count; i++)
				{
					array2[i] = ((BaseChildNodeCollection.Action)this.Actions[i]).Save();
				}
				array[0] = array2;
			}
			if (base.List.Count > 0)
			{
				ArrayList arrayList = new ArrayList(4);
				ArrayList arrayList2 = new ArrayList(4);
				for (int j = 0; j < base.List.Count; j++)
				{
					object obj = ((IStateManager)base.List[j]).SaveViewState();
					if (obj != null)
					{
						arrayList.Add(j);
						arrayList2.Add(obj);
					}
				}
				if (arrayList.Count > 0)
				{
					array[1] = new object[]
					{
						arrayList,
						arrayList2
					};
				}
			}
			if (array[0] != null || array[1] != null)
			{
				return array;
			}
			return null;
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00004594 File Offset: 0x00003594
		void IStateManager.TrackViewState()
		{
			this._Tracking = true;
			foreach (object obj in base.List)
			{
				BaseChildNode baseChildNode = (BaseChildNode)obj;
				((IStateManager)baseChildNode).TrackViewState();
			}
		}

		// Token: 0x04000021 RID: 33
		private bool _Tracking = false;

		// Token: 0x04000022 RID: 34
		private bool _Reloading = false;

		// Token: 0x04000023 RID: 35
		private ArrayList _Actions = new ArrayList(4);

		// Token: 0x02000010 RID: 16
		private enum ActionType
		{
			// Token: 0x04000025 RID: 37
			Clear,
			// Token: 0x04000026 RID: 38
			Insert,
			// Token: 0x04000027 RID: 39
			Remove
		}

		// Token: 0x02000011 RID: 17
		private class Action
		{
			// Token: 0x17000016 RID: 22
			// (get) Token: 0x060000B4 RID: 180 RVA: 0x00004630 File Offset: 0x00003630
			// (set) Token: 0x060000B5 RID: 181 RVA: 0x00004644 File Offset: 0x00003644
			public string NodeType
			{
				get
				{
					return this.nodeType;
				}
				set
				{
					this.nodeType = value;
					int num = Array.IndexOf(BaseChildNodeCollection.Action.knownTypes, this.nodeType);
					if (num >= 0)
					{
						this.nodeTypeIndex = num;
					}
				}
			}

			// Token: 0x060000B6 RID: 182 RVA: 0x00004674 File Offset: 0x00003674
			public void Load(object stateObj)
			{
				if (stateObj == null)
				{
					return;
				}
				object[] array = (object[])stateObj;
				this.ActionType = (BaseChildNodeCollection.ActionType)array[0];
				switch (this.ActionType)
				{
				case BaseChildNodeCollection.ActionType.Insert:
					this.Index = (int)array[1];
					if (array[2] is string)
					{
						this.nodeType = (string)array[2];
						return;
					}
					this.nodeTypeIndex = (int)array[2];
					this.nodeType = BaseChildNodeCollection.Action.knownTypes[this.nodeTypeIndex];
					return;
				case BaseChildNodeCollection.ActionType.Remove:
					this.Index = (int)array[1];
					return;
				default:
					return;
				}
			}

			// Token: 0x060000B7 RID: 183 RVA: 0x00004710 File Offset: 0x00003710
			public object Save()
			{
				object[] array;
				switch (this.ActionType)
				{
				case BaseChildNodeCollection.ActionType.Insert:
					array = new object[]
					{
						null,
						this.Index,
						(this.nodeTypeIndex >= 0) ? this.nodeTypeIndex : this.nodeType
					};
					break;
				case BaseChildNodeCollection.ActionType.Remove:
					array = new object[]
					{
						null,
						this.Index
					};
					break;
				default:
					array = new object[1];
					break;
				}
				array[0] = this.ActionType;
				return array;
			}

			// Token: 0x060000B8 RID: 184 RVA: 0x0000479C File Offset: 0x0000379C
			public BaseChildNodeCollection.Action Clone()
			{
				return new BaseChildNodeCollection.Action
				{
					ActionType = this.ActionType,
					Index = this.Index,
					nodeType = this.nodeType,
					nodeTypeIndex = this.nodeTypeIndex
				};
			}

			// Token: 0x04000028 RID: 40
			public BaseChildNodeCollection.ActionType ActionType;

			// Token: 0x04000029 RID: 41
			public int Index;

			// Token: 0x0400002A RID: 42
			private string nodeType = string.Empty;

			// Token: 0x0400002B RID: 43
			private int nodeTypeIndex = -1;

			// Token: 0x0400002C RID: 44
			private static string[] knownTypes = new string[]
			{
				typeof(Tab).AssemblyQualifiedName,
				typeof(TabSeparator).AssemblyQualifiedName,
				typeof(TreeNode).AssemblyQualifiedName,
				typeof(TreeNodeType).AssemblyQualifiedName,
				typeof(ToolbarLabel).AssemblyQualifiedName,
				typeof(ToolbarButton).AssemblyQualifiedName,
				typeof(ToolbarCheckButton).AssemblyQualifiedName,
				typeof(ToolbarCheckGroup).AssemblyQualifiedName,
				typeof(ToolbarSeparator).AssemblyQualifiedName,
				typeof(ToolbarDropDownList).AssemblyQualifiedName,
				typeof(ToolbarTextBox).AssemblyQualifiedName
			};
		}
	}
}
