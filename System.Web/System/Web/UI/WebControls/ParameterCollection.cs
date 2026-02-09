using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;
using System.Globalization;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200049C RID: 1180
	[Editor("System.Web.UI.Design.WebControls.ParameterCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
	public class ParameterCollection : StateManagedCollection
	{
		// Token: 0x1700112A RID: 4394
		public Parameter this[int index]
		{
			get
			{
				return (Parameter)((IList)this)[index];
			}
			set
			{
				((IList)this)[index] = value;
			}
		}

		// Token: 0x1700112B RID: 4395
		public Parameter this[string name]
		{
			get
			{
				int parameterIndex = this.GetParameterIndex(name);
				if (parameterIndex == -1)
				{
					return null;
				}
				return this[parameterIndex];
			}
			set
			{
				int parameterIndex = this.GetParameterIndex(name);
				if (parameterIndex == -1)
				{
					this.Add(value);
					return;
				}
				this[parameterIndex] = value;
			}
		}

		// Token: 0x140000DA RID: 218
		// (add) Token: 0x06003AD4 RID: 15060 RVA: 0x000BEC42 File Offset: 0x000BCE42
		// (remove) Token: 0x06003AD5 RID: 15061 RVA: 0x000BEC5B File Offset: 0x000BCE5B
		public event EventHandler ParametersChanged
		{
			add
			{
				this._parametersChangedHandler = (EventHandler)Delegate.Combine(this._parametersChangedHandler, value);
			}
			remove
			{
				this._parametersChangedHandler = (EventHandler)Delegate.Remove(this._parametersChangedHandler, value);
			}
		}

		// Token: 0x06003AD6 RID: 15062 RVA: 0x000A9A6D File Offset: 0x000A7C6D
		public int Add(Parameter parameter)
		{
			return ((IList)this).Add(parameter);
		}

		// Token: 0x06003AD7 RID: 15063 RVA: 0x000BEC74 File Offset: 0x000BCE74
		public int Add(string name, string value)
		{
			return ((IList)this).Add(new Parameter(name, TypeCode.Empty, value));
		}

		// Token: 0x06003AD8 RID: 15064 RVA: 0x000BEC84 File Offset: 0x000BCE84
		public int Add(string name, TypeCode type, string value)
		{
			return ((IList)this).Add(new Parameter(name, type, value));
		}

		// Token: 0x06003AD9 RID: 15065 RVA: 0x000BEC94 File Offset: 0x000BCE94
		public int Add(string name, DbType dbType, string value)
		{
			return ((IList)this).Add(new Parameter(name, dbType, value));
		}

		// Token: 0x06003ADA RID: 15066 RVA: 0x000BECA4 File Offset: 0x000BCEA4
		internal void CallOnParametersChanged()
		{
			this.OnParametersChanged(EventArgs.Empty);
		}

		// Token: 0x06003ADB RID: 15067 RVA: 0x00095C04 File Offset: 0x00093E04
		public bool Contains(Parameter parameter)
		{
			return ((IList)this).Contains(parameter);
		}

		// Token: 0x06003ADC RID: 15068 RVA: 0x000B7999 File Offset: 0x000B5B99
		public void CopyTo(Parameter[] parameterArray, int index)
		{
			base.CopyTo(parameterArray, index);
		}

		// Token: 0x06003ADD RID: 15069 RVA: 0x000BECB4 File Offset: 0x000BCEB4
		protected override object CreateKnownType(int index)
		{
			switch (index)
			{
			case 0:
				return new ControlParameter();
			case 1:
				return new CookieParameter();
			case 2:
				return new FormParameter();
			case 3:
				return new Parameter();
			case 4:
				return new QueryStringParameter();
			case 5:
				return new SessionParameter();
			case 6:
				return new ProfileParameter();
			default:
				throw new ArgumentOutOfRangeException("index");
			}
		}

		// Token: 0x06003ADE RID: 15070 RVA: 0x000BED19 File Offset: 0x000BCF19
		protected override Type[] GetKnownTypes()
		{
			return ParameterCollection.knownTypes;
		}

		// Token: 0x06003ADF RID: 15071 RVA: 0x000BED20 File Offset: 0x000BCF20
		private int GetParameterIndex(string name)
		{
			for (int i = 0; i < base.Count; i++)
			{
				if (string.Equals(this[i].Name, name, StringComparison.OrdinalIgnoreCase))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06003AE0 RID: 15072 RVA: 0x000BED58 File Offset: 0x000BCF58
		public IOrderedDictionary GetValues(HttpContext context, Control control)
		{
			this.UpdateValues(context, control);
			IOrderedDictionary orderedDictionary = new OrderedDictionary();
			foreach (object obj in this)
			{
				Parameter parameter = (Parameter)obj;
				string key = parameter.Name;
				int num = 1;
				while (orderedDictionary.Contains(key))
				{
					key = parameter.Name + num.ToString(CultureInfo.InvariantCulture);
					num++;
				}
				orderedDictionary.Add(key, parameter.ParameterValue);
			}
			return orderedDictionary;
		}

		// Token: 0x06003AE1 RID: 15073 RVA: 0x00095C89 File Offset: 0x00093E89
		public int IndexOf(Parameter parameter)
		{
			return ((IList)this).IndexOf(parameter);
		}

		// Token: 0x06003AE2 RID: 15074 RVA: 0x00095C92 File Offset: 0x00093E92
		public void Insert(int index, Parameter parameter)
		{
			((IList)this).Insert(index, parameter);
		}

		// Token: 0x06003AE3 RID: 15075 RVA: 0x000BEDF8 File Offset: 0x000BCFF8
		protected override void OnClearComplete()
		{
			base.OnClearComplete();
			this.OnParametersChanged(EventArgs.Empty);
		}

		// Token: 0x06003AE4 RID: 15076 RVA: 0x000BEE0B File Offset: 0x000BD00B
		protected override void OnInsert(int index, object value)
		{
			base.OnInsert(index, value);
			((Parameter)value).SetOwner(this);
		}

		// Token: 0x06003AE5 RID: 15077 RVA: 0x000BEE21 File Offset: 0x000BD021
		protected override void OnInsertComplete(int index, object value)
		{
			base.OnInsertComplete(index, value);
			this.OnParametersChanged(EventArgs.Empty);
		}

		// Token: 0x06003AE6 RID: 15078 RVA: 0x000BEE36 File Offset: 0x000BD036
		protected virtual void OnParametersChanged(EventArgs e)
		{
			if (this._parametersChangedHandler != null)
			{
				this._parametersChangedHandler(this, e);
			}
		}

		// Token: 0x06003AE7 RID: 15079 RVA: 0x000BEE4D File Offset: 0x000BD04D
		protected override void OnRemoveComplete(int index, object value)
		{
			base.OnRemoveComplete(index, value);
			((Parameter)value).SetOwner(null);
			this.OnParametersChanged(EventArgs.Empty);
		}

		// Token: 0x06003AE8 RID: 15080 RVA: 0x000BEE6E File Offset: 0x000BD06E
		protected override void OnValidate(object o)
		{
			base.OnValidate(o);
			if (!(o is Parameter))
			{
				throw new ArgumentException(SR.GetString("ParameterCollection_NotParameter"), "o");
			}
		}

		// Token: 0x06003AE9 RID: 15081 RVA: 0x00095D49 File Offset: 0x00093F49
		public void Remove(Parameter parameter)
		{
			((IList)this).Remove(parameter);
		}

		// Token: 0x06003AEA RID: 15082 RVA: 0x00095D40 File Offset: 0x00093F40
		public void RemoveAt(int index)
		{
			((IList)this).RemoveAt(index);
		}

		// Token: 0x06003AEB RID: 15083 RVA: 0x000BEE94 File Offset: 0x000BD094
		protected override void SetDirtyObject(object o)
		{
			((Parameter)o).SetDirty();
		}

		// Token: 0x06003AEC RID: 15084 RVA: 0x000BEEA4 File Offset: 0x000BD0A4
		public void UpdateValues(HttpContext context, Control control)
		{
			foreach (object obj in this)
			{
				Parameter parameter = (Parameter)obj;
				parameter.UpdateValue(context, control);
			}
		}

		// Token: 0x0400230D RID: 8973
		private EventHandler _parametersChangedHandler;

		// Token: 0x0400230E RID: 8974
		private static readonly Type[] knownTypes = new Type[]
		{
			typeof(ControlParameter),
			typeof(CookieParameter),
			typeof(FormParameter),
			typeof(Parameter),
			typeof(QueryStringParameter),
			typeof(SessionParameter),
			typeof(ProfileParameter)
		};
	}
}
