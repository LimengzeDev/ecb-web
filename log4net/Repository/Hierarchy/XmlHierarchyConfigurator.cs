using System;
using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Security;
using System.Xml;
using log4net.Appender;
using log4net.Core;
using log4net.ObjectRenderer;
using log4net.Util;

namespace log4net.Repository.Hierarchy
{
	// Token: 0x020000D7 RID: 215
	public class XmlHierarchyConfigurator
	{
		// Token: 0x06000661 RID: 1633 RVA: 0x00018468 File Offset: 0x00017468
		public XmlHierarchyConfigurator(Hierarchy hierarchy)
		{
			this.m_hierarchy = hierarchy;
			this.m_appenderBag = new Hashtable();
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x00018488 File Offset: 0x00017488
		public void Configure(XmlElement element)
		{
			if (element != null && this.m_hierarchy != null)
			{
				string localName = element.LocalName;
				if (localName != "log4net")
				{
					LogLog.Error(XmlHierarchyConfigurator.declaringType, "Xml element is - not a <log4net> element.");
				}
				else
				{
					if (!LogLog.EmitInternalMessages)
					{
						string attribute = element.GetAttribute("emitDebug");
						LogLog.Debug(XmlHierarchyConfigurator.declaringType, "emitDebug attribute [" + attribute + "].");
						if (attribute.Length > 0 && attribute != "null")
						{
							LogLog.EmitInternalMessages = OptionConverter.ToBoolean(attribute, true);
						}
						else
						{
							LogLog.Debug(XmlHierarchyConfigurator.declaringType, "Ignoring emitDebug attribute.");
						}
					}
					if (!LogLog.InternalDebugging)
					{
						string attribute2 = element.GetAttribute("debug");
						LogLog.Debug(XmlHierarchyConfigurator.declaringType, "debug attribute [" + attribute2 + "].");
						if (attribute2.Length > 0 && attribute2 != "null")
						{
							LogLog.InternalDebugging = OptionConverter.ToBoolean(attribute2, true);
						}
						else
						{
							LogLog.Debug(XmlHierarchyConfigurator.declaringType, "Ignoring debug attribute.");
						}
						string attribute3 = element.GetAttribute("configDebug");
						if (attribute3.Length > 0 && attribute3 != "null")
						{
							LogLog.Warn(XmlHierarchyConfigurator.declaringType, "The \"configDebug\" attribute is deprecated.");
							LogLog.Warn(XmlHierarchyConfigurator.declaringType, "Use the \"debug\" attribute instead.");
							LogLog.InternalDebugging = OptionConverter.ToBoolean(attribute3, true);
						}
					}
					XmlHierarchyConfigurator.ConfigUpdateMode configUpdateMode = XmlHierarchyConfigurator.ConfigUpdateMode.Merge;
					string attribute4 = element.GetAttribute("update");
					if (attribute4 != null && attribute4.Length > 0)
					{
						try
						{
							configUpdateMode = (XmlHierarchyConfigurator.ConfigUpdateMode)OptionConverter.ConvertStringTo(typeof(XmlHierarchyConfigurator.ConfigUpdateMode), attribute4);
						}
						catch
						{
							LogLog.Error(XmlHierarchyConfigurator.declaringType, "Invalid update attribute value [" + attribute4 + "]");
						}
					}
					LogLog.Debug(XmlHierarchyConfigurator.declaringType, "Configuration update mode [" + configUpdateMode.ToString() + "].");
					if (configUpdateMode == XmlHierarchyConfigurator.ConfigUpdateMode.Overwrite)
					{
						this.m_hierarchy.ResetConfiguration();
						LogLog.Debug(XmlHierarchyConfigurator.declaringType, "Configuration reset before reading config.");
					}
					foreach (object obj in element.ChildNodes)
					{
						XmlNode xmlNode = (XmlNode)obj;
						if (xmlNode.NodeType == XmlNodeType.Element)
						{
							XmlElement xmlElement = (XmlElement)xmlNode;
							if (xmlElement.LocalName == "logger")
							{
								this.ParseLogger(xmlElement);
							}
							else if (xmlElement.LocalName == "category")
							{
								this.ParseLogger(xmlElement);
							}
							else if (xmlElement.LocalName == "root")
							{
								this.ParseRoot(xmlElement);
							}
							else if (xmlElement.LocalName == "renderer")
							{
								this.ParseRenderer(xmlElement);
							}
							else if (!(xmlElement.LocalName == "appender"))
							{
								this.SetParameter(xmlElement, this.m_hierarchy);
							}
						}
					}
					string attribute5 = element.GetAttribute("threshold");
					LogLog.Debug(XmlHierarchyConfigurator.declaringType, "Hierarchy Threshold [" + attribute5 + "]");
					if (attribute5.Length > 0 && attribute5 != "null")
					{
						Level level = (Level)this.ConvertStringTo(typeof(Level), attribute5);
						if (level != null)
						{
							this.m_hierarchy.Threshold = level;
						}
						else
						{
							LogLog.Warn(XmlHierarchyConfigurator.declaringType, "Unable to set hierarchy threshold using value [" + attribute5 + "] (with acceptable conversion types)");
						}
					}
				}
			}
		}

		// Token: 0x06000663 RID: 1635 RVA: 0x00018910 File Offset: 0x00017910
		protected IAppender FindAppenderByReference(XmlElement appenderRef)
		{
			string attribute = appenderRef.GetAttribute("ref");
			IAppender appender = (IAppender)this.m_appenderBag[attribute];
			IAppender result;
			if (appender != null)
			{
				result = appender;
			}
			else
			{
				XmlElement xmlElement = null;
				if (attribute != null && attribute.Length > 0)
				{
					foreach (object obj in appenderRef.OwnerDocument.GetElementsByTagName("appender"))
					{
						XmlElement xmlElement2 = (XmlElement)obj;
						if (xmlElement2.GetAttribute("name") == attribute)
						{
							xmlElement = xmlElement2;
							break;
						}
					}
				}
				if (xmlElement == null)
				{
					LogLog.Error(XmlHierarchyConfigurator.declaringType, "XmlHierarchyConfigurator: No appender named [" + attribute + "] could be found.");
					result = null;
				}
				else
				{
					appender = this.ParseAppender(xmlElement);
					if (appender != null)
					{
						this.m_appenderBag[attribute] = appender;
					}
					result = appender;
				}
			}
			return result;
		}

		// Token: 0x06000664 RID: 1636 RVA: 0x00018A4C File Offset: 0x00017A4C
		protected IAppender ParseAppender(XmlElement appenderElement)
		{
			string attribute = appenderElement.GetAttribute("name");
			string attribute2 = appenderElement.GetAttribute("type");
			LogLog.Debug(XmlHierarchyConfigurator.declaringType, string.Concat(new string[]
			{
				"Loading Appender [",
				attribute,
				"] type: [",
				attribute2,
				"]"
			}));
			IAppender result;
			try
			{
				IAppender appender = (IAppender)Activator.CreateInstance(SystemInfo.GetTypeFromString(attribute2, true, true));
				appender.Name = attribute;
				foreach (object obj in appenderElement.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					if (xmlNode.NodeType == XmlNodeType.Element)
					{
						XmlElement xmlElement = (XmlElement)xmlNode;
						if (xmlElement.LocalName == "appender-ref")
						{
							string attribute3 = xmlElement.GetAttribute("ref");
							IAppenderAttachable appenderAttachable = appender as IAppenderAttachable;
							if (appenderAttachable != null)
							{
								LogLog.Debug(XmlHierarchyConfigurator.declaringType, string.Concat(new string[]
								{
									"Attaching appender named [",
									attribute3,
									"] to appender named [",
									appender.Name,
									"]."
								}));
								IAppender appender2 = this.FindAppenderByReference(xmlElement);
								if (appender2 != null)
								{
									appenderAttachable.AddAppender(appender2);
								}
							}
							else
							{
								LogLog.Error(XmlHierarchyConfigurator.declaringType, string.Concat(new string[]
								{
									"Requesting attachment of appender named [",
									attribute3,
									"] to appender named [",
									appender.Name,
									"] which does not implement log4net.Core.IAppenderAttachable."
								}));
							}
						}
						else
						{
							this.SetParameter(xmlElement, appender);
						}
					}
				}
				IOptionHandler optionHandler = appender as IOptionHandler;
				if (optionHandler != null)
				{
					optionHandler.ActivateOptions();
				}
				LogLog.Debug(XmlHierarchyConfigurator.declaringType, "Created Appender [" + attribute + "]");
				result = appender;
			}
			catch (Exception exception)
			{
				LogLog.Error(XmlHierarchyConfigurator.declaringType, string.Concat(new string[]
				{
					"Could not create Appender [",
					attribute,
					"] of type [",
					attribute2,
					"]. Reported error follows."
				}), exception);
				result = null;
			}
			return result;
		}

		// Token: 0x06000665 RID: 1637 RVA: 0x00018CFC File Offset: 0x00017CFC
		protected void ParseLogger(XmlElement loggerElement)
		{
			string attribute = loggerElement.GetAttribute("name");
			LogLog.Debug(XmlHierarchyConfigurator.declaringType, "Retrieving an instance of log4net.Repository.Logger for logger [" + attribute + "].");
			Logger logger = this.m_hierarchy.GetLogger(attribute) as Logger;
			lock (logger)
			{
				bool flag2 = OptionConverter.ToBoolean(loggerElement.GetAttribute("additivity"), true);
				LogLog.Debug(XmlHierarchyConfigurator.declaringType, string.Concat(new object[]
				{
					"Setting [",
					logger.Name,
					"] additivity to [",
					flag2,
					"]."
				}));
				logger.Additivity = flag2;
				this.ParseChildrenOfLoggerElement(loggerElement, logger, false);
			}
		}

		// Token: 0x06000666 RID: 1638 RVA: 0x00018DE8 File Offset: 0x00017DE8
		protected void ParseRoot(XmlElement rootElement)
		{
			Logger root = this.m_hierarchy.Root;
			lock (root)
			{
				this.ParseChildrenOfLoggerElement(rootElement, root, true);
			}
		}

		// Token: 0x06000667 RID: 1639 RVA: 0x00018E40 File Offset: 0x00017E40
		protected void ParseChildrenOfLoggerElement(XmlElement catElement, Logger log, bool isRoot)
		{
			log.RemoveAllAppenders();
			foreach (object obj in catElement.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.NodeType == XmlNodeType.Element)
				{
					XmlElement xmlElement = (XmlElement)xmlNode;
					if (xmlElement.LocalName == "appender-ref")
					{
						IAppender appender = this.FindAppenderByReference(xmlElement);
						string attribute = xmlElement.GetAttribute("ref");
						if (appender != null)
						{
							LogLog.Debug(XmlHierarchyConfigurator.declaringType, string.Concat(new string[]
							{
								"Adding appender named [",
								attribute,
								"] to logger [",
								log.Name,
								"]."
							}));
							log.AddAppender(appender);
						}
						else
						{
							LogLog.Error(XmlHierarchyConfigurator.declaringType, "Appender named [" + attribute + "] not found.");
						}
					}
					else if (xmlElement.LocalName == "level" || xmlElement.LocalName == "priority")
					{
						this.ParseLevel(xmlElement, log, isRoot);
					}
					else
					{
						this.SetParameter(xmlElement, log);
					}
				}
			}
			IOptionHandler optionHandler = log as IOptionHandler;
			if (optionHandler != null)
			{
				optionHandler.ActivateOptions();
			}
		}

		// Token: 0x06000668 RID: 1640 RVA: 0x00018FF4 File Offset: 0x00017FF4
		protected void ParseRenderer(XmlElement element)
		{
			string attribute = element.GetAttribute("renderingClass");
			string attribute2 = element.GetAttribute("renderedClass");
			LogLog.Debug(XmlHierarchyConfigurator.declaringType, string.Concat(new string[]
			{
				"Rendering class [",
				attribute,
				"], Rendered class [",
				attribute2,
				"]."
			}));
			IObjectRenderer objectRenderer = (IObjectRenderer)OptionConverter.InstantiateByClassName(attribute, typeof(IObjectRenderer), null);
			if (objectRenderer == null)
			{
				LogLog.Error(XmlHierarchyConfigurator.declaringType, "Could not instantiate renderer [" + attribute + "].");
			}
			else
			{
				try
				{
					this.m_hierarchy.RendererMap.Put(SystemInfo.GetTypeFromString(attribute2, true, true), objectRenderer);
				}
				catch (Exception exception)
				{
					LogLog.Error(XmlHierarchyConfigurator.declaringType, "Could not find class [" + attribute2 + "].", exception);
				}
			}
		}

		// Token: 0x06000669 RID: 1641 RVA: 0x000190F0 File Offset: 0x000180F0
		protected void ParseLevel(XmlElement element, Logger log, bool isRoot)
		{
			string text = log.Name;
			if (isRoot)
			{
				text = "root";
			}
			string attribute = element.GetAttribute("value");
			LogLog.Debug(XmlHierarchyConfigurator.declaringType, string.Concat(new string[]
			{
				"Logger [",
				text,
				"] Level string is [",
				attribute,
				"]."
			}));
			if ("inherited" == attribute)
			{
				if (isRoot)
				{
					LogLog.Error(XmlHierarchyConfigurator.declaringType, "Root level cannot be inherited. Ignoring directive.");
				}
				else
				{
					LogLog.Debug(XmlHierarchyConfigurator.declaringType, "Logger [" + text + "] level set to inherit from parent.");
					log.Level = null;
				}
			}
			else
			{
				log.Level = log.Hierarchy.LevelMap[attribute];
				if (log.Level == null)
				{
					LogLog.Error(XmlHierarchyConfigurator.declaringType, string.Concat(new string[]
					{
						"Undefined level [",
						attribute,
						"] on Logger [",
						text,
						"]."
					}));
				}
				else
				{
					LogLog.Debug(XmlHierarchyConfigurator.declaringType, string.Concat(new object[]
					{
						"Logger [",
						text,
						"] level set to [name=\"",
						log.Level.Name,
						"\",value=",
						log.Level.Value,
						"]."
					}));
				}
			}
		}

		// Token: 0x0600066A RID: 1642 RVA: 0x00019284 File Offset: 0x00018284
		protected void SetParameter(XmlElement element, object target)
		{
			string text = element.GetAttribute("name");
			if (element.LocalName != "param" || text == null || text.Length == 0)
			{
				text = element.LocalName;
			}
			Type type = target.GetType();
			Type type2 = null;
			PropertyInfo propertyInfo = null;
			MethodInfo methodInfo = null;
			propertyInfo = type.GetProperty(text, BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (propertyInfo != null && propertyInfo.CanWrite)
			{
				type2 = propertyInfo.PropertyType;
			}
			else
			{
				propertyInfo = null;
				methodInfo = this.FindMethodInfo(type, text);
				if (methodInfo != null)
				{
					type2 = methodInfo.GetParameters()[0].ParameterType;
				}
			}
			if (type2 == null)
			{
				LogLog.Error(XmlHierarchyConfigurator.declaringType, string.Concat(new string[]
				{
					"XmlHierarchyConfigurator: Cannot find Property [",
					text,
					"] to set object on [",
					target.ToString(),
					"]"
				}));
			}
			else
			{
				string text2 = null;
				if (element.GetAttributeNode("value") != null)
				{
					text2 = element.GetAttribute("value");
				}
				else if (element.HasChildNodes)
				{
					foreach (object obj in element.ChildNodes)
					{
						XmlNode xmlNode = (XmlNode)obj;
						if (xmlNode.NodeType == XmlNodeType.CDATA || xmlNode.NodeType == XmlNodeType.Text)
						{
							if (text2 == null)
							{
								text2 = xmlNode.InnerText;
							}
							else
							{
								text2 += xmlNode.InnerText;
							}
						}
					}
				}
				if (text2 != null)
				{
					try
					{
						IDictionary dictionary = Environment.GetEnvironmentVariables();
						if (this.HasCaseInsensitiveEnvironment)
						{
							dictionary = this.CreateCaseInsensitiveWrapper(dictionary);
						}
						text2 = OptionConverter.SubstituteVariables(text2, dictionary);
					}
					catch (SecurityException)
					{
						LogLog.Debug(XmlHierarchyConfigurator.declaringType, "Security exception while trying to expand environment variables. Error Ignored. No Expansion.");
					}
					Type type3 = null;
					string attribute = element.GetAttribute("type");
					if (attribute != null && attribute.Length > 0)
					{
						try
						{
							Type typeFromString = SystemInfo.GetTypeFromString(attribute, true, true);
							LogLog.Debug(XmlHierarchyConfigurator.declaringType, string.Concat(new string[]
							{
								"Parameter [",
								text,
								"] specified subtype [",
								typeFromString.FullName,
								"]"
							}));
							if (!type2.IsAssignableFrom(typeFromString))
							{
								if (OptionConverter.CanConvertTypeTo(typeFromString, type2))
								{
									type3 = type2;
									type2 = typeFromString;
								}
								else
								{
									LogLog.Error(XmlHierarchyConfigurator.declaringType, string.Concat(new string[]
									{
										"subtype [",
										typeFromString.FullName,
										"] set on [",
										text,
										"] is not a subclass of property type [",
										type2.FullName,
										"] and there are no acceptable type conversions."
									}));
								}
							}
							else
							{
								type2 = typeFromString;
							}
						}
						catch (Exception exception)
						{
							LogLog.Error(XmlHierarchyConfigurator.declaringType, string.Concat(new string[]
							{
								"Failed to find type [",
								attribute,
								"] set on [",
								text,
								"]"
							}), exception);
						}
					}
					object obj2 = this.ConvertStringTo(type2, text2);
					if (obj2 != null && type3 != null)
					{
						LogLog.Debug(XmlHierarchyConfigurator.declaringType, string.Concat(new string[]
						{
							"Performing additional conversion of value from [",
							obj2.GetType().Name,
							"] to [",
							type3.Name,
							"]"
						}));
						obj2 = OptionConverter.ConvertTypeTo(obj2, type3);
					}
					if (obj2 != null)
					{
						if (propertyInfo != null)
						{
							LogLog.Debug(XmlHierarchyConfigurator.declaringType, string.Concat(new string[]
							{
								"Setting Property [",
								propertyInfo.Name,
								"] to ",
								obj2.GetType().Name,
								" value [",
								obj2.ToString(),
								"]"
							}));
							try
							{
								propertyInfo.SetValue(target, obj2, BindingFlags.SetProperty, null, null, CultureInfo.InvariantCulture);
							}
							catch (TargetInvocationException ex)
							{
								LogLog.Error(XmlHierarchyConfigurator.declaringType, string.Concat(new object[]
								{
									"Failed to set parameter [",
									propertyInfo.Name,
									"] on object [",
									target,
									"] using value [",
									obj2,
									"]"
								}), ex.InnerException);
							}
						}
						else if (methodInfo != null)
						{
							LogLog.Debug(XmlHierarchyConfigurator.declaringType, string.Concat(new string[]
							{
								"Setting Collection Property [",
								methodInfo.Name,
								"] to ",
								obj2.GetType().Name,
								" value [",
								obj2.ToString(),
								"]"
							}));
							try
							{
								methodInfo.Invoke(target, BindingFlags.InvokeMethod, null, new object[]
								{
									obj2
								}, CultureInfo.InvariantCulture);
							}
							catch (TargetInvocationException ex)
							{
								LogLog.Error(XmlHierarchyConfigurator.declaringType, string.Concat(new object[]
								{
									"Failed to set parameter [",
									text,
									"] on object [",
									target,
									"] using value [",
									obj2,
									"]"
								}), ex.InnerException);
							}
						}
					}
					else
					{
						LogLog.Warn(XmlHierarchyConfigurator.declaringType, string.Concat(new object[]
						{
							"Unable to set property [",
							text,
							"] on object [",
							target,
							"] using value [",
							text2,
							"] (with acceptable conversion types)"
						}));
					}
				}
				else
				{
					object obj3 = null;
					if (type2 == typeof(string) && !this.HasAttributesOrElements(element))
					{
						obj3 = "";
					}
					else
					{
						Type defaultTargetType = null;
						if (XmlHierarchyConfigurator.IsTypeConstructible(type2))
						{
							defaultTargetType = type2;
						}
						obj3 = this.CreateObjectFromXml(element, defaultTargetType, type2);
					}
					if (obj3 == null)
					{
						LogLog.Error(XmlHierarchyConfigurator.declaringType, "Failed to create object to set param: " + text);
					}
					else if (propertyInfo != null)
					{
						LogLog.Debug(XmlHierarchyConfigurator.declaringType, string.Concat(new object[]
						{
							"Setting Property [",
							propertyInfo.Name,
							"] to object [",
							obj3,
							"]"
						}));
						try
						{
							propertyInfo.SetValue(target, obj3, BindingFlags.SetProperty, null, null, CultureInfo.InvariantCulture);
						}
						catch (TargetInvocationException ex)
						{
							LogLog.Error(XmlHierarchyConfigurator.declaringType, string.Concat(new object[]
							{
								"Failed to set parameter [",
								propertyInfo.Name,
								"] on object [",
								target,
								"] using value [",
								obj3,
								"]"
							}), ex.InnerException);
						}
					}
					else if (methodInfo != null)
					{
						LogLog.Debug(XmlHierarchyConfigurator.declaringType, string.Concat(new object[]
						{
							"Setting Collection Property [",
							methodInfo.Name,
							"] to object [",
							obj3,
							"]"
						}));
						try
						{
							methodInfo.Invoke(target, BindingFlags.InvokeMethod, null, new object[]
							{
								obj3
							}, CultureInfo.InvariantCulture);
						}
						catch (TargetInvocationException ex)
						{
							LogLog.Error(XmlHierarchyConfigurator.declaringType, string.Concat(new object[]
							{
								"Failed to set parameter [",
								methodInfo.Name,
								"] on object [",
								target,
								"] using value [",
								obj3,
								"]"
							}), ex.InnerException);
						}
					}
				}
			}
		}

		// Token: 0x0600066B RID: 1643 RVA: 0x00019BA8 File Offset: 0x00018BA8
		private bool HasAttributesOrElements(XmlElement element)
		{
			foreach (object obj in element.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.NodeType == XmlNodeType.Attribute || xmlNode.NodeType == XmlNodeType.Element)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x00019C34 File Offset: 0x00018C34
		private static bool IsTypeConstructible(Type type)
		{
			if (type.IsClass && !type.IsAbstract)
			{
				ConstructorInfo constructor = type.GetConstructor(new Type[0]);
				if (constructor != null && !constructor.IsAbstract && !constructor.IsPrivate)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600066D RID: 1645 RVA: 0x00019C90 File Offset: 0x00018C90
		private MethodInfo FindMethodInfo(Type targetType, string name)
		{
			string strB = "Add" + name;
			MethodInfo[] methods = targetType.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			foreach (MethodInfo methodInfo in methods)
			{
				if (!methodInfo.IsStatic)
				{
					if (string.Compare(methodInfo.Name, name, true, CultureInfo.InvariantCulture) == 0 || string.Compare(methodInfo.Name, strB, true, CultureInfo.InvariantCulture) == 0)
					{
						ParameterInfo[] parameters = methodInfo.GetParameters();
						if (parameters.Length == 1)
						{
							return methodInfo;
						}
					}
				}
			}
			return null;
		}

		// Token: 0x0600066E RID: 1646 RVA: 0x00019D48 File Offset: 0x00018D48
		protected object ConvertStringTo(Type type, string value)
		{
			object result;
			if (typeof(Level) == type)
			{
				Level level = this.m_hierarchy.LevelMap[value];
				if (level == null)
				{
					LogLog.Error(XmlHierarchyConfigurator.declaringType, "XmlHierarchyConfigurator: Unknown Level Specified [" + value + "]");
				}
				result = level;
			}
			else
			{
				result = OptionConverter.ConvertStringTo(type, value);
			}
			return result;
		}

		// Token: 0x0600066F RID: 1647 RVA: 0x00019DBC File Offset: 0x00018DBC
		protected object CreateObjectFromXml(XmlElement element, Type defaultTargetType, Type typeConstraint)
		{
			Type type = null;
			string attribute = element.GetAttribute("type");
			if (attribute == null || attribute.Length == 0)
			{
				if (defaultTargetType == null)
				{
					LogLog.Error(XmlHierarchyConfigurator.declaringType, "Object type not specified. Cannot create object of type [" + typeConstraint.FullName + "]. Missing Value or Type.");
					return null;
				}
				type = defaultTargetType;
			}
			else
			{
				try
				{
					type = SystemInfo.GetTypeFromString(attribute, true, true);
				}
				catch (Exception exception)
				{
					LogLog.Error(XmlHierarchyConfigurator.declaringType, "Failed to find type [" + attribute + "]", exception);
					return null;
				}
			}
			bool flag = false;
			if (typeConstraint != null)
			{
				if (!typeConstraint.IsAssignableFrom(type))
				{
					if (!OptionConverter.CanConvertTypeTo(type, typeConstraint))
					{
						LogLog.Error(XmlHierarchyConfigurator.declaringType, string.Concat(new string[]
						{
							"Object type [",
							type.FullName,
							"] is not assignable to type [",
							typeConstraint.FullName,
							"]. There are no acceptable type conversions."
						}));
						return null;
					}
					flag = true;
				}
			}
			object obj = null;
			try
			{
				obj = Activator.CreateInstance(type);
			}
			catch (Exception ex)
			{
				LogLog.Error(XmlHierarchyConfigurator.declaringType, "XmlHierarchyConfigurator: Failed to construct object of type [" + type.FullName + "] Exception: " + ex.ToString());
			}
			foreach (object obj2 in element.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj2;
				if (xmlNode.NodeType == XmlNodeType.Element)
				{
					this.SetParameter((XmlElement)xmlNode, obj);
				}
			}
			IOptionHandler optionHandler = obj as IOptionHandler;
			if (optionHandler != null)
			{
				optionHandler.ActivateOptions();
			}
			object result;
			if (flag)
			{
				result = OptionConverter.ConvertTypeTo(obj, typeConstraint);
			}
			else
			{
				result = obj;
			}
			return result;
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x06000670 RID: 1648 RVA: 0x0001A00C File Offset: 0x0001900C
		private bool HasCaseInsensitiveEnvironment
		{
			get
			{
				PlatformID platform = Environment.OSVersion.Platform;
				return platform != PlatformID.Unix && platform != PlatformID.MacOSX;
			}
		}

		// Token: 0x06000671 RID: 1649 RVA: 0x0001A038 File Offset: 0x00019038
		private IDictionary CreateCaseInsensitiveWrapper(IDictionary dict)
		{
			IDictionary result;
			if (dict == null)
			{
				result = dict;
			}
			else
			{
				Hashtable hashtable = SystemInfo.CreateCaseInsensitiveHashtable();
				foreach (object obj in dict)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					hashtable[dictionaryEntry.Key] = dictionaryEntry.Value;
				}
				result = hashtable;
			}
			return result;
		}

		// Token: 0x0400026E RID: 622
		private const string CONFIGURATION_TAG = "log4net";

		// Token: 0x0400026F RID: 623
		private const string RENDERER_TAG = "renderer";

		// Token: 0x04000270 RID: 624
		private const string APPENDER_TAG = "appender";

		// Token: 0x04000271 RID: 625
		private const string APPENDER_REF_TAG = "appender-ref";

		// Token: 0x04000272 RID: 626
		private const string PARAM_TAG = "param";

		// Token: 0x04000273 RID: 627
		private const string CATEGORY_TAG = "category";

		// Token: 0x04000274 RID: 628
		private const string PRIORITY_TAG = "priority";

		// Token: 0x04000275 RID: 629
		private const string LOGGER_TAG = "logger";

		// Token: 0x04000276 RID: 630
		private const string NAME_ATTR = "name";

		// Token: 0x04000277 RID: 631
		private const string TYPE_ATTR = "type";

		// Token: 0x04000278 RID: 632
		private const string VALUE_ATTR = "value";

		// Token: 0x04000279 RID: 633
		private const string ROOT_TAG = "root";

		// Token: 0x0400027A RID: 634
		private const string LEVEL_TAG = "level";

		// Token: 0x0400027B RID: 635
		private const string REF_ATTR = "ref";

		// Token: 0x0400027C RID: 636
		private const string ADDITIVITY_ATTR = "additivity";

		// Token: 0x0400027D RID: 637
		private const string THRESHOLD_ATTR = "threshold";

		// Token: 0x0400027E RID: 638
		private const string CONFIG_DEBUG_ATTR = "configDebug";

		// Token: 0x0400027F RID: 639
		private const string INTERNAL_DEBUG_ATTR = "debug";

		// Token: 0x04000280 RID: 640
		private const string EMIT_INTERNAL_DEBUG_ATTR = "emitDebug";

		// Token: 0x04000281 RID: 641
		private const string CONFIG_UPDATE_MODE_ATTR = "update";

		// Token: 0x04000282 RID: 642
		private const string RENDERING_TYPE_ATTR = "renderingClass";

		// Token: 0x04000283 RID: 643
		private const string RENDERED_TYPE_ATTR = "renderedClass";

		// Token: 0x04000284 RID: 644
		private const string INHERITED = "inherited";

		// Token: 0x04000285 RID: 645
		private Hashtable m_appenderBag;

		// Token: 0x04000286 RID: 646
		private readonly Hierarchy m_hierarchy;

		// Token: 0x04000287 RID: 647
		private static readonly Type declaringType = typeof(XmlHierarchyConfigurator);

		// Token: 0x020000D8 RID: 216
		private enum ConfigUpdateMode
		{
			// Token: 0x04000289 RID: 649
			Merge,
			// Token: 0x0400028A RID: 650
			Overwrite
		}
	}
}
