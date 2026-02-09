using System;
using System.Configuration;

namespace System.Diagnostics
{
	// Token: 0x020004B8 RID: 1208
	internal class TypedElement : ConfigurationElement
	{
		// Token: 0x06002D21 RID: 11553 RVA: 0x000CB160 File Offset: 0x000C9360
		public TypedElement(Type baseType)
		{
			this._properties = new ConfigurationPropertyCollection();
			this._properties.Add(TypedElement._propTypeName);
			this._properties.Add(TypedElement._propInitData);
			this._baseType = baseType;
		}

		// Token: 0x17000AEA RID: 2794
		// (get) Token: 0x06002D22 RID: 11554 RVA: 0x000CB19A File Offset: 0x000C939A
		// (set) Token: 0x06002D23 RID: 11555 RVA: 0x000CB1AC File Offset: 0x000C93AC
		[ConfigurationProperty("initializeData", DefaultValue = "")]
		public string InitData
		{
			get
			{
				return (string)base[TypedElement._propInitData];
			}
			set
			{
				base[TypedElement._propInitData] = value;
			}
		}

		// Token: 0x17000AEB RID: 2795
		// (get) Token: 0x06002D24 RID: 11556 RVA: 0x000CB1BA File Offset: 0x000C93BA
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x17000AEC RID: 2796
		// (get) Token: 0x06002D25 RID: 11557 RVA: 0x000CB1C2 File Offset: 0x000C93C2
		// (set) Token: 0x06002D26 RID: 11558 RVA: 0x000CB1D4 File Offset: 0x000C93D4
		[ConfigurationProperty("type", IsRequired = true, DefaultValue = "")]
		public virtual string TypeName
		{
			get
			{
				return (string)base[TypedElement._propTypeName];
			}
			set
			{
				base[TypedElement._propTypeName] = value;
			}
		}

		// Token: 0x06002D27 RID: 11559 RVA: 0x000CB1E2 File Offset: 0x000C93E2
		protected object BaseGetRuntimeObject()
		{
			if (this._runtimeObject == null)
			{
				this._runtimeObject = TraceUtils.GetRuntimeObject(this.TypeName, this._baseType, this.InitData);
			}
			return this._runtimeObject;
		}

		// Token: 0x040026EB RID: 9963
		protected static readonly ConfigurationProperty _propTypeName = new ConfigurationProperty("type", typeof(string), string.Empty, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsTypeStringTransformationRequired);

		// Token: 0x040026EC RID: 9964
		protected static readonly ConfigurationProperty _propInitData = new ConfigurationProperty("initializeData", typeof(string), string.Empty, ConfigurationPropertyOptions.None);

		// Token: 0x040026ED RID: 9965
		protected ConfigurationPropertyCollection _properties;

		// Token: 0x040026EE RID: 9966
		protected object _runtimeObject;

		// Token: 0x040026EF RID: 9967
		private Type _baseType;
	}
}
