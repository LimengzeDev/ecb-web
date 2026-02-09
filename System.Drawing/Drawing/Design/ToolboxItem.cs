using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Windows.Forms;

namespace System.Drawing.Design
{
	// Token: 0x0200007F RID: 127
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[Serializable]
	public class ToolboxItem : ISerializable
	{
		// Token: 0x06000876 RID: 2166 RVA: 0x00020E45 File Offset: 0x0001F045
		public ToolboxItem()
		{
			if (!ToolboxItem.isScalingInitialized)
			{
				if (DpiHelper.IsScalingRequired)
				{
					ToolboxItem.iconWidth = DpiHelper.LogicalToDeviceUnitsX(16);
					ToolboxItem.iconHeight = DpiHelper.LogicalToDeviceUnitsY(16);
				}
				ToolboxItem.isScalingInitialized = true;
			}
		}

		// Token: 0x06000877 RID: 2167 RVA: 0x00020E79 File Offset: 0x0001F079
		public ToolboxItem(Type toolType) : this()
		{
			this.Initialize(toolType);
		}

		// Token: 0x06000878 RID: 2168 RVA: 0x00020E88 File Offset: 0x0001F088
		private ToolboxItem(SerializationInfo info, StreamingContext context) : this()
		{
			this.Deserialize(info, context);
		}

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x06000879 RID: 2169 RVA: 0x00020E98 File Offset: 0x0001F098
		// (set) Token: 0x0600087A RID: 2170 RVA: 0x00020EAF File Offset: 0x0001F0AF
		public AssemblyName AssemblyName
		{
			get
			{
				return (AssemblyName)this.Properties["AssemblyName"];
			}
			set
			{
				this.Properties["AssemblyName"] = value;
			}
		}

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x0600087B RID: 2171 RVA: 0x00020EC4 File Offset: 0x0001F0C4
		// (set) Token: 0x0600087C RID: 2172 RVA: 0x00020EF7 File Offset: 0x0001F0F7
		public AssemblyName[] DependentAssemblies
		{
			get
			{
				AssemblyName[] array = (AssemblyName[])this.Properties["DependentAssemblies"];
				if (array != null)
				{
					return (AssemblyName[])array.Clone();
				}
				return null;
			}
			set
			{
				this.Properties["DependentAssemblies"] = value.Clone();
			}
		}

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x0600087D RID: 2173 RVA: 0x00020F0F File Offset: 0x0001F10F
		// (set) Token: 0x0600087E RID: 2174 RVA: 0x00020F26 File Offset: 0x0001F126
		public Bitmap Bitmap
		{
			get
			{
				return (Bitmap)this.Properties["Bitmap"];
			}
			set
			{
				this.Properties["Bitmap"] = value;
			}
		}

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x0600087F RID: 2175 RVA: 0x00020F39 File Offset: 0x0001F139
		// (set) Token: 0x06000880 RID: 2176 RVA: 0x00020F50 File Offset: 0x0001F150
		public Bitmap OriginalBitmap
		{
			get
			{
				return (Bitmap)this.Properties["OriginalBitmap"];
			}
			set
			{
				this.Properties["OriginalBitmap"] = value;
			}
		}

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x06000881 RID: 2177 RVA: 0x00020F63 File Offset: 0x0001F163
		// (set) Token: 0x06000882 RID: 2178 RVA: 0x00020F7A File Offset: 0x0001F17A
		public string Company
		{
			get
			{
				return (string)this.Properties["Company"];
			}
			set
			{
				this.Properties["Company"] = value;
			}
		}

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x06000883 RID: 2179 RVA: 0x00020F8D File Offset: 0x0001F18D
		public virtual string ComponentType
		{
			get
			{
				return SR.GetString("DotNET_ComponentType");
			}
		}

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x06000884 RID: 2180 RVA: 0x00020F99 File Offset: 0x0001F199
		// (set) Token: 0x06000885 RID: 2181 RVA: 0x00020FB0 File Offset: 0x0001F1B0
		public string Description
		{
			get
			{
				return (string)this.Properties["Description"];
			}
			set
			{
				this.Properties["Description"] = value;
			}
		}

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x06000886 RID: 2182 RVA: 0x00020FC3 File Offset: 0x0001F1C3
		// (set) Token: 0x06000887 RID: 2183 RVA: 0x00020FDA File Offset: 0x0001F1DA
		public string DisplayName
		{
			get
			{
				return (string)this.Properties["DisplayName"];
			}
			set
			{
				this.Properties["DisplayName"] = value;
			}
		}

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x06000888 RID: 2184 RVA: 0x00020FED File Offset: 0x0001F1ED
		// (set) Token: 0x06000889 RID: 2185 RVA: 0x00021004 File Offset: 0x0001F204
		public ICollection Filter
		{
			get
			{
				return (ICollection)this.Properties["Filter"];
			}
			set
			{
				this.Properties["Filter"] = value;
			}
		}

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x0600088A RID: 2186 RVA: 0x00021017 File Offset: 0x0001F217
		// (set) Token: 0x0600088B RID: 2187 RVA: 0x0002102E File Offset: 0x0001F22E
		public bool IsTransient
		{
			get
			{
				return (bool)this.Properties["IsTransient"];
			}
			set
			{
				this.Properties["IsTransient"] = value;
			}
		}

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x0600088C RID: 2188 RVA: 0x00021046 File Offset: 0x0001F246
		public virtual bool Locked
		{
			get
			{
				return this.locked;
			}
		}

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x0600088D RID: 2189 RVA: 0x0002104E File Offset: 0x0001F24E
		public IDictionary Properties
		{
			get
			{
				if (this.properties == null)
				{
					this.properties = new ToolboxItem.LockableDictionary(this, 8);
				}
				return this.properties;
			}
		}

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x0600088E RID: 2190 RVA: 0x0002106B File Offset: 0x0001F26B
		// (set) Token: 0x0600088F RID: 2191 RVA: 0x00021082 File Offset: 0x0001F282
		public string TypeName
		{
			get
			{
				return (string)this.Properties["TypeName"];
			}
			set
			{
				this.Properties["TypeName"] = value;
			}
		}

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x06000890 RID: 2192 RVA: 0x00021095 File Offset: 0x0001F295
		public virtual string Version
		{
			get
			{
				if (this.AssemblyName != null)
				{
					return this.AssemblyName.Version.ToString();
				}
				return string.Empty;
			}
		}

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x06000891 RID: 2193 RVA: 0x000210B5 File Offset: 0x0001F2B5
		// (remove) Token: 0x06000892 RID: 2194 RVA: 0x000210CE File Offset: 0x0001F2CE
		public event ToolboxComponentsCreatedEventHandler ComponentsCreated
		{
			add
			{
				this.componentsCreatedEvent = (ToolboxComponentsCreatedEventHandler)Delegate.Combine(this.componentsCreatedEvent, value);
			}
			remove
			{
				this.componentsCreatedEvent = (ToolboxComponentsCreatedEventHandler)Delegate.Remove(this.componentsCreatedEvent, value);
			}
		}

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x06000893 RID: 2195 RVA: 0x000210E7 File Offset: 0x0001F2E7
		// (remove) Token: 0x06000894 RID: 2196 RVA: 0x00021100 File Offset: 0x0001F300
		public event ToolboxComponentsCreatingEventHandler ComponentsCreating
		{
			add
			{
				this.componentsCreatingEvent = (ToolboxComponentsCreatingEventHandler)Delegate.Combine(this.componentsCreatingEvent, value);
			}
			remove
			{
				this.componentsCreatingEvent = (ToolboxComponentsCreatingEventHandler)Delegate.Remove(this.componentsCreatingEvent, value);
			}
		}

		// Token: 0x06000895 RID: 2197 RVA: 0x00021119 File Offset: 0x0001F319
		protected void CheckUnlocked()
		{
			if (this.Locked)
			{
				throw new InvalidOperationException(SR.GetString("ToolboxItemLocked"));
			}
		}

		// Token: 0x06000896 RID: 2198 RVA: 0x00021133 File Offset: 0x0001F333
		public IComponent[] CreateComponents()
		{
			return this.CreateComponents(null);
		}

		// Token: 0x06000897 RID: 2199 RVA: 0x0002113C File Offset: 0x0001F33C
		public IComponent[] CreateComponents(IDesignerHost host)
		{
			this.OnComponentsCreating(new ToolboxComponentsCreatingEventArgs(host));
			IComponent[] array = this.CreateComponentsCore(host, new Hashtable());
			if (array != null && array.Length != 0)
			{
				this.OnComponentsCreated(new ToolboxComponentsCreatedEventArgs(array));
			}
			return array;
		}

		// Token: 0x06000898 RID: 2200 RVA: 0x00021178 File Offset: 0x0001F378
		public IComponent[] CreateComponents(IDesignerHost host, IDictionary defaultValues)
		{
			this.OnComponentsCreating(new ToolboxComponentsCreatingEventArgs(host));
			IComponent[] array = this.CreateComponentsCore(host, defaultValues);
			if (array != null && array.Length != 0)
			{
				this.OnComponentsCreated(new ToolboxComponentsCreatedEventArgs(array));
			}
			return array;
		}

		// Token: 0x06000899 RID: 2201 RVA: 0x000211B0 File Offset: 0x0001F3B0
		protected virtual IComponent[] CreateComponentsCore(IDesignerHost host)
		{
			ArrayList arrayList = new ArrayList();
			Type type = this.GetType(host, this.AssemblyName, this.TypeName, true);
			if (type != null)
			{
				if (host != null)
				{
					arrayList.Add(host.CreateComponent(type));
				}
				else if (typeof(IComponent).IsAssignableFrom(type))
				{
					arrayList.Add(TypeDescriptor.CreateInstance(null, type, null, null));
				}
			}
			IComponent[] array = new IComponent[arrayList.Count];
			arrayList.CopyTo(array, 0);
			return array;
		}

		// Token: 0x0600089A RID: 2202 RVA: 0x0002122C File Offset: 0x0001F42C
		protected virtual IComponent[] CreateComponentsCore(IDesignerHost host, IDictionary defaultValues)
		{
			IComponent[] array = this.CreateComponentsCore(host);
			if (host != null)
			{
				for (int i = 0; i < array.Length; i++)
				{
					IComponentInitializer componentInitializer = host.GetDesigner(array[i]) as IComponentInitializer;
					if (componentInitializer != null)
					{
						bool flag = true;
						try
						{
							componentInitializer.InitializeNewComponent(defaultValues);
							flag = false;
						}
						finally
						{
							if (flag)
							{
								for (int j = 0; j < array.Length; j++)
								{
									host.DestroyComponent(array[j]);
								}
							}
						}
					}
				}
			}
			return array;
		}

		// Token: 0x0600089B RID: 2203 RVA: 0x000212A4 File Offset: 0x0001F4A4
		protected virtual void Deserialize(SerializationInfo info, StreamingContext context)
		{
			string[] array = null;
			foreach (SerializationEntry serializationEntry in info)
			{
				if (serializationEntry.Name.Equals("PropertyNames"))
				{
					array = (serializationEntry.Value as string[]);
					break;
				}
			}
			if (array == null)
			{
				array = new string[]
				{
					"AssemblyName",
					"Bitmap",
					"DisplayName",
					"Filter",
					"IsTransient",
					"TypeName"
				};
			}
			foreach (SerializationEntry serializationEntry2 in info)
			{
				foreach (string text in array)
				{
					if (text.Equals(serializationEntry2.Name))
					{
						this.Properties[serializationEntry2.Name] = serializationEntry2.Value;
						break;
					}
				}
			}
			bool boolean = info.GetBoolean("Locked");
			if (boolean)
			{
				this.Lock();
			}
		}

		// Token: 0x0600089C RID: 2204 RVA: 0x000213A0 File Offset: 0x0001F5A0
		private static bool AreAssemblyNamesEqual(AssemblyName name1, AssemblyName name2)
		{
			return name1 == name2 || (name1 != null && name2 != null && name1.FullName == name2.FullName);
		}

		// Token: 0x0600089D RID: 2205 RVA: 0x000213C4 File Offset: 0x0001F5C4
		public override bool Equals(object obj)
		{
			if (this == obj)
			{
				return true;
			}
			if (obj == null)
			{
				return false;
			}
			if (!(obj.GetType() == base.GetType()))
			{
				return false;
			}
			ToolboxItem toolboxItem = (ToolboxItem)obj;
			return this.TypeName == toolboxItem.TypeName && ToolboxItem.AreAssemblyNamesEqual(this.AssemblyName, toolboxItem.AssemblyName) && this.DisplayName == toolboxItem.DisplayName;
		}

		// Token: 0x0600089E RID: 2206 RVA: 0x00021434 File Offset: 0x0001F634
		public override int GetHashCode()
		{
			string typeName = this.TypeName;
			int num = (typeName != null) ? typeName.GetHashCode() : 0;
			return num ^ this.DisplayName.GetHashCode();
		}

		// Token: 0x0600089F RID: 2207 RVA: 0x00021464 File Offset: 0x0001F664
		protected virtual object FilterPropertyValue(string propertyName, object value)
		{
			if (!(propertyName == "AssemblyName"))
			{
				if (!(propertyName == "DisplayName") && !(propertyName == "TypeName"))
				{
					if (!(propertyName == "Filter"))
					{
						if (propertyName == "IsTransient")
						{
							if (value == null)
							{
								value = false;
							}
						}
					}
					else if (value == null)
					{
						value = new ToolboxItemFilterAttribute[0];
					}
				}
				else if (value == null)
				{
					value = string.Empty;
				}
			}
			else if (value != null)
			{
				value = ((AssemblyName)value).Clone();
			}
			return value;
		}

		// Token: 0x060008A0 RID: 2208 RVA: 0x000214EB File Offset: 0x0001F6EB
		public Type GetType(IDesignerHost host)
		{
			return this.GetType(host, this.AssemblyName, this.TypeName, false);
		}

		// Token: 0x060008A1 RID: 2209 RVA: 0x00021504 File Offset: 0x0001F704
		protected virtual Type GetType(IDesignerHost host, AssemblyName assemblyName, string typeName, bool reference)
		{
			ITypeResolutionService typeResolutionService = null;
			Type type = null;
			if (typeName == null)
			{
				throw new ArgumentNullException("typeName");
			}
			if (host != null)
			{
				typeResolutionService = (ITypeResolutionService)host.GetService(typeof(ITypeResolutionService));
			}
			if (typeResolutionService != null)
			{
				if (reference)
				{
					if (assemblyName != null)
					{
						typeResolutionService.ReferenceAssembly(assemblyName);
						type = typeResolutionService.GetType(typeName);
					}
					else
					{
						type = typeResolutionService.GetType(typeName);
						if (type == null)
						{
							type = Type.GetType(typeName);
						}
						if (type != null)
						{
							typeResolutionService.ReferenceAssembly(type.Assembly.GetName());
						}
					}
				}
				else
				{
					if (assemblyName != null)
					{
						Assembly assembly = typeResolutionService.GetAssembly(assemblyName);
						if (assembly != null)
						{
							type = assembly.GetType(typeName);
						}
					}
					if (type == null)
					{
						type = typeResolutionService.GetType(typeName);
					}
				}
			}
			else if (!string.IsNullOrEmpty(typeName))
			{
				if (assemblyName != null)
				{
					Assembly assembly2 = null;
					try
					{
						assembly2 = Assembly.Load(assemblyName);
					}
					catch (FileNotFoundException)
					{
					}
					catch (BadImageFormatException)
					{
					}
					catch (IOException)
					{
					}
					if (assembly2 == null && assemblyName.CodeBase != null && assemblyName.CodeBase.Length > 0)
					{
						try
						{
							assembly2 = Assembly.LoadFrom(assemblyName.CodeBase);
						}
						catch (FileNotFoundException)
						{
						}
						catch (BadImageFormatException)
						{
						}
						catch (IOException)
						{
						}
					}
					if (assembly2 != null)
					{
						type = assembly2.GetType(typeName);
					}
				}
				if (type == null)
				{
					type = Type.GetType(typeName, false);
				}
			}
			return type;
		}

		// Token: 0x060008A2 RID: 2210 RVA: 0x00021690 File Offset: 0x0001F890
		private AssemblyName GetNonRetargetedAssemblyName(Type type, AssemblyName policiedAssemblyName)
		{
			if (type == null || policiedAssemblyName == null)
			{
				return null;
			}
			if (type.Assembly.FullName == policiedAssemblyName.FullName)
			{
				return policiedAssemblyName;
			}
			foreach (AssemblyName assemblyName in type.Assembly.GetReferencedAssemblies())
			{
				if (assemblyName.FullName == policiedAssemblyName.FullName)
				{
					return assemblyName;
				}
			}
			foreach (AssemblyName assemblyName2 in type.Assembly.GetReferencedAssemblies())
			{
				if (assemblyName2.Name == policiedAssemblyName.Name)
				{
					return assemblyName2;
				}
			}
			foreach (AssemblyName assemblyName3 in type.Assembly.GetReferencedAssemblies())
			{
				try
				{
					Assembly assembly = Assembly.Load(assemblyName3);
					if (assembly != null && assembly.FullName == policiedAssemblyName.FullName)
					{
						return assemblyName3;
					}
				}
				catch
				{
				}
			}
			return null;
		}

		// Token: 0x060008A3 RID: 2211 RVA: 0x000217A4 File Offset: 0x0001F9A4
		public virtual void Initialize(Type type)
		{
			this.CheckUnlocked();
			if (type != null)
			{
				this.TypeName = type.FullName;
				AssemblyName name = type.Assembly.GetName(true);
				if (type.Assembly.GlobalAssemblyCache)
				{
					name.CodeBase = null;
				}
				Dictionary<string, AssemblyName> dictionary = new Dictionary<string, AssemblyName>();
				Type type2 = type;
				while (type2 != null)
				{
					AssemblyName name2 = type2.Assembly.GetName(true);
					AssemblyName nonRetargetedAssemblyName = this.GetNonRetargetedAssemblyName(type, name2);
					if (nonRetargetedAssemblyName != null && !dictionary.ContainsKey(nonRetargetedAssemblyName.FullName))
					{
						dictionary[nonRetargetedAssemblyName.FullName] = nonRetargetedAssemblyName;
					}
					type2 = type2.BaseType;
				}
				AssemblyName[] array = new AssemblyName[dictionary.Count];
				int num = 0;
				foreach (AssemblyName assemblyName in dictionary.Values)
				{
					array[num++] = assemblyName;
				}
				this.DependentAssemblies = array;
				this.AssemblyName = name;
				this.DisplayName = type.Name;
				if (!type.Assembly.ReflectionOnly)
				{
					object[] customAttributes = type.Assembly.GetCustomAttributes(typeof(AssemblyCompanyAttribute), true);
					if (customAttributes != null && customAttributes.Length != 0)
					{
						AssemblyCompanyAttribute assemblyCompanyAttribute = customAttributes[0] as AssemblyCompanyAttribute;
						if (assemblyCompanyAttribute != null && assemblyCompanyAttribute.Company != null)
						{
							this.Company = assemblyCompanyAttribute.Company;
						}
					}
					DescriptionAttribute descriptionAttribute = (DescriptionAttribute)TypeDescriptor.GetAttributes(type)[typeof(DescriptionAttribute)];
					if (descriptionAttribute != null)
					{
						this.Description = descriptionAttribute.Description;
					}
					ToolboxBitmapAttribute toolboxBitmapAttribute = (ToolboxBitmapAttribute)TypeDescriptor.GetAttributes(type)[typeof(ToolboxBitmapAttribute)];
					if (toolboxBitmapAttribute != null)
					{
						Bitmap bitmap = toolboxBitmapAttribute.GetImage(type, false) as Bitmap;
						if (bitmap != null)
						{
							this.OriginalBitmap = toolboxBitmapAttribute.GetOriginalBitmap();
							if (bitmap.Width != ToolboxItem.iconWidth || bitmap.Height != ToolboxItem.iconHeight)
							{
								bitmap = new Bitmap(bitmap, new Size(ToolboxItem.iconWidth, ToolboxItem.iconHeight));
							}
						}
						this.Bitmap = bitmap;
					}
					bool flag = false;
					ArrayList arrayList = new ArrayList();
					foreach (object obj in TypeDescriptor.GetAttributes(type))
					{
						Attribute attribute = (Attribute)obj;
						ToolboxItemFilterAttribute toolboxItemFilterAttribute = attribute as ToolboxItemFilterAttribute;
						if (toolboxItemFilterAttribute != null)
						{
							if (toolboxItemFilterAttribute.FilterString.Equals(this.TypeName))
							{
								flag = true;
							}
							arrayList.Add(toolboxItemFilterAttribute);
						}
					}
					if (!flag)
					{
						arrayList.Add(new ToolboxItemFilterAttribute(this.TypeName));
					}
					this.Filter = (ToolboxItemFilterAttribute[])arrayList.ToArray(typeof(ToolboxItemFilterAttribute));
				}
			}
		}

		// Token: 0x060008A4 RID: 2212 RVA: 0x00021A70 File Offset: 0x0001FC70
		public virtual void Lock()
		{
			this.locked = true;
		}

		// Token: 0x060008A5 RID: 2213 RVA: 0x00021A79 File Offset: 0x0001FC79
		protected virtual void OnComponentsCreated(ToolboxComponentsCreatedEventArgs args)
		{
			if (this.componentsCreatedEvent != null)
			{
				this.componentsCreatedEvent(this, args);
			}
		}

		// Token: 0x060008A6 RID: 2214 RVA: 0x00021A90 File Offset: 0x0001FC90
		protected virtual void OnComponentsCreating(ToolboxComponentsCreatingEventArgs args)
		{
			if (this.componentsCreatingEvent != null)
			{
				this.componentsCreatingEvent(this, args);
			}
		}

		// Token: 0x060008A7 RID: 2215 RVA: 0x00021AA8 File Offset: 0x0001FCA8
		protected virtual void Serialize(SerializationInfo info, StreamingContext context)
		{
			bool traceVerbose = ToolboxItem.ToolboxItemPersist.TraceVerbose;
			info.AddValue("Locked", this.Locked);
			ArrayList arrayList = new ArrayList(this.Properties.Count);
			foreach (object obj in this.Properties)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				arrayList.Add(dictionaryEntry.Key);
				info.AddValue((string)dictionaryEntry.Key, dictionaryEntry.Value);
			}
			info.AddValue("PropertyNames", (string[])arrayList.ToArray(typeof(string)));
		}

		// Token: 0x060008A8 RID: 2216 RVA: 0x00021B70 File Offset: 0x0001FD70
		public override string ToString()
		{
			return this.DisplayName;
		}

		// Token: 0x060008A9 RID: 2217 RVA: 0x00021B78 File Offset: 0x0001FD78
		protected void ValidatePropertyType(string propertyName, object value, Type expectedType, bool allowNull)
		{
			if (value == null)
			{
				if (!allowNull)
				{
					throw new ArgumentNullException("value");
				}
			}
			else if (!expectedType.IsInstanceOfType(value))
			{
				throw new ArgumentException(SR.GetString("ToolboxItemInvalidPropertyType", new object[]
				{
					propertyName,
					expectedType.FullName
				}), "value");
			}
		}

		// Token: 0x060008AA RID: 2218 RVA: 0x00021BC8 File Offset: 0x0001FDC8
		protected virtual object ValidatePropertyValue(string propertyName, object value)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(propertyName);
			if (num <= 1629252038U)
			{
				if (num <= 278446637U)
				{
					if (num != 81274633U)
					{
						if (num != 278446637U)
						{
							return value;
						}
						if (!(propertyName == "IsTransient"))
						{
							return value;
						}
						this.ValidatePropertyType(propertyName, value, typeof(bool), false);
						return value;
					}
					else
					{
						if (!(propertyName == "OriginalBitmap"))
						{
							return value;
						}
						this.ValidatePropertyType(propertyName, value, typeof(Bitmap), true);
						return value;
					}
				}
				else if (num != 982935374U)
				{
					if (num != 1629252038U)
					{
						return value;
					}
					if (!(propertyName == "AssemblyName"))
					{
						return value;
					}
					this.ValidatePropertyType(propertyName, value, typeof(AssemblyName), true);
					return value;
				}
				else if (!(propertyName == "TypeName"))
				{
					return value;
				}
			}
			else if (num <= 1725856265U)
			{
				if (num != 1651150918U)
				{
					if (num != 1725856265U)
					{
						return value;
					}
					if (!(propertyName == "Description"))
					{
						return value;
					}
				}
				else
				{
					if (!(propertyName == "Bitmap"))
					{
						return value;
					}
					this.ValidatePropertyType(propertyName, value, typeof(Bitmap), true);
					return value;
				}
			}
			else if (num != 3250523996U)
			{
				if (num != 4104765591U)
				{
					if (num != 4176258230U)
					{
						return value;
					}
					if (!(propertyName == "DisplayName"))
					{
						return value;
					}
				}
				else
				{
					if (!(propertyName == "Filter"))
					{
						return value;
					}
					this.ValidatePropertyType(propertyName, value, typeof(ICollection), true);
					int num2 = 0;
					ICollection collection = (ICollection)value;
					if (collection != null)
					{
						foreach (object obj in collection)
						{
							if (obj is ToolboxItemFilterAttribute)
							{
								num2++;
							}
						}
					}
					ToolboxItemFilterAttribute[] array = new ToolboxItemFilterAttribute[num2];
					if (collection != null)
					{
						num2 = 0;
						foreach (object obj2 in collection)
						{
							ToolboxItemFilterAttribute toolboxItemFilterAttribute = obj2 as ToolboxItemFilterAttribute;
							if (toolboxItemFilterAttribute != null)
							{
								array[num2++] = toolboxItemFilterAttribute;
							}
						}
					}
					return array;
				}
			}
			else if (!(propertyName == "Company"))
			{
				return value;
			}
			this.ValidatePropertyType(propertyName, value, typeof(string), true);
			if (value == null)
			{
				value = string.Empty;
			}
			return value;
		}

		// Token: 0x060008AB RID: 2219 RVA: 0x00021E6C File Offset: 0x0002006C
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			IntSecurity.UnmanagedCode.Demand();
			this.Serialize(info, context);
		}

		// Token: 0x0400070D RID: 1805
		private static TraceSwitch ToolboxItemPersist = new TraceSwitch("ToolboxPersisting", "ToolboxItem: write data");

		// Token: 0x0400070E RID: 1806
		private static object EventComponentsCreated = new object();

		// Token: 0x0400070F RID: 1807
		private static object EventComponentsCreating = new object();

		// Token: 0x04000710 RID: 1808
		private static bool isScalingInitialized = false;

		// Token: 0x04000711 RID: 1809
		private const int ICON_DIMENSION = 16;

		// Token: 0x04000712 RID: 1810
		private static int iconWidth = 16;

		// Token: 0x04000713 RID: 1811
		private static int iconHeight = 16;

		// Token: 0x04000714 RID: 1812
		private bool locked;

		// Token: 0x04000715 RID: 1813
		private ToolboxItem.LockableDictionary properties;

		// Token: 0x04000716 RID: 1814
		private ToolboxComponentsCreatedEventHandler componentsCreatedEvent;

		// Token: 0x04000717 RID: 1815
		private ToolboxComponentsCreatingEventHandler componentsCreatingEvent;

		// Token: 0x02000124 RID: 292
		private class LockableDictionary : Hashtable
		{
			// Token: 0x06000F86 RID: 3974 RVA: 0x0002DD71 File Offset: 0x0002BF71
			internal LockableDictionary(ToolboxItem item, int capacity) : base(capacity)
			{
				this._item = item;
			}

			// Token: 0x170003FD RID: 1021
			// (get) Token: 0x06000F87 RID: 3975 RVA: 0x0002DD81 File Offset: 0x0002BF81
			public override bool IsFixedSize
			{
				get
				{
					return this._item.Locked;
				}
			}

			// Token: 0x170003FE RID: 1022
			// (get) Token: 0x06000F88 RID: 3976 RVA: 0x0002DD81 File Offset: 0x0002BF81
			public override bool IsReadOnly
			{
				get
				{
					return this._item.Locked;
				}
			}

			// Token: 0x170003FF RID: 1023
			public override object this[object key]
			{
				get
				{
					string propertyName = this.GetPropertyName(key);
					object value = base[propertyName];
					return this._item.FilterPropertyValue(propertyName, value);
				}
				set
				{
					string propertyName = this.GetPropertyName(key);
					value = this._item.ValidatePropertyValue(propertyName, value);
					this.CheckSerializable(value);
					this._item.CheckUnlocked();
					base[propertyName] = value;
				}
			}

			// Token: 0x06000F8B RID: 3979 RVA: 0x0002DDFC File Offset: 0x0002BFFC
			public override void Add(object key, object value)
			{
				string propertyName = this.GetPropertyName(key);
				value = this._item.ValidatePropertyValue(propertyName, value);
				this.CheckSerializable(value);
				this._item.CheckUnlocked();
				base.Add(propertyName, value);
			}

			// Token: 0x06000F8C RID: 3980 RVA: 0x0002DE3A File Offset: 0x0002C03A
			private void CheckSerializable(object value)
			{
				if (value != null && !value.GetType().IsSerializable)
				{
					throw new ArgumentException(SR.GetString("ToolboxItemValueNotSerializable", new object[]
					{
						value.GetType().FullName
					}));
				}
			}

			// Token: 0x06000F8D RID: 3981 RVA: 0x0002DE70 File Offset: 0x0002C070
			public override void Clear()
			{
				this._item.CheckUnlocked();
				base.Clear();
			}

			// Token: 0x06000F8E RID: 3982 RVA: 0x0002DE84 File Offset: 0x0002C084
			private string GetPropertyName(object key)
			{
				if (key == null)
				{
					throw new ArgumentNullException("key");
				}
				string text = key as string;
				if (text == null || text.Length == 0)
				{
					throw new ArgumentException(SR.GetString("ToolboxItemInvalidKey"), "key");
				}
				return text;
			}

			// Token: 0x06000F8F RID: 3983 RVA: 0x0002DEC7 File Offset: 0x0002C0C7
			public override void Remove(object key)
			{
				this._item.CheckUnlocked();
				base.Remove(key);
			}

			// Token: 0x04000C71 RID: 3185
			private ToolboxItem _item;
		}
	}
}
