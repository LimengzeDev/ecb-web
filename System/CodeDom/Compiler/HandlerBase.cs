using System;
using System.Configuration;
using System.Globalization;
using System.Xml;

namespace System.CodeDom.Compiler
{
	// Token: 0x0200066D RID: 1645
	internal static class HandlerBase
	{
		// Token: 0x06003B92 RID: 15250 RVA: 0x000F5F5C File Offset: 0x000F415C
		private static XmlNode GetAndRemoveAttribute(XmlNode node, string attrib, bool fRequired)
		{
			XmlNode xmlNode = node.Attributes.RemoveNamedItem(attrib);
			if (fRequired && xmlNode == null)
			{
				throw new ConfigurationErrorsException(SR.GetString("Config_missing_required_attribute", new object[]
				{
					attrib,
					node.Name
				}), node);
			}
			return xmlNode;
		}

		// Token: 0x06003B93 RID: 15251 RVA: 0x000F5FA4 File Offset: 0x000F41A4
		private static XmlNode GetAndRemoveStringAttributeInternal(XmlNode node, string attrib, bool fRequired, ref string val)
		{
			XmlNode andRemoveAttribute = HandlerBase.GetAndRemoveAttribute(node, attrib, fRequired);
			if (andRemoveAttribute != null)
			{
				val = andRemoveAttribute.Value;
			}
			return andRemoveAttribute;
		}

		// Token: 0x06003B94 RID: 15252 RVA: 0x000F5FC6 File Offset: 0x000F41C6
		internal static XmlNode GetAndRemoveStringAttribute(XmlNode node, string attrib, ref string val)
		{
			return HandlerBase.GetAndRemoveStringAttributeInternal(node, attrib, false, ref val);
		}

		// Token: 0x06003B95 RID: 15253 RVA: 0x000F5FD1 File Offset: 0x000F41D1
		internal static XmlNode GetAndRemoveRequiredNonEmptyStringAttribute(XmlNode node, string attrib, ref string val)
		{
			return HandlerBase.GetAndRemoveNonEmptyStringAttributeInternal(node, attrib, true, ref val);
		}

		// Token: 0x06003B96 RID: 15254 RVA: 0x000F5FDC File Offset: 0x000F41DC
		private static XmlNode GetAndRemoveNonEmptyStringAttributeInternal(XmlNode node, string attrib, bool fRequired, ref string val)
		{
			XmlNode andRemoveStringAttributeInternal = HandlerBase.GetAndRemoveStringAttributeInternal(node, attrib, fRequired, ref val);
			if (andRemoveStringAttributeInternal != null && val.Length == 0)
			{
				throw new ConfigurationErrorsException(SR.GetString("Empty_attribute", new object[]
				{
					attrib
				}), andRemoveStringAttributeInternal);
			}
			return andRemoveStringAttributeInternal;
		}

		// Token: 0x06003B97 RID: 15255 RVA: 0x000F601C File Offset: 0x000F421C
		private static XmlNode GetAndRemoveIntegerAttributeInternal(XmlNode node, string attrib, bool fRequired, ref int val)
		{
			XmlNode andRemoveAttribute = HandlerBase.GetAndRemoveAttribute(node, attrib, fRequired);
			if (andRemoveAttribute != null)
			{
				if (andRemoveAttribute.Value.Trim() != andRemoveAttribute.Value)
				{
					throw new ConfigurationErrorsException(SR.GetString("Config_invalid_integer_attribute", new object[]
					{
						andRemoveAttribute.Name
					}), andRemoveAttribute);
				}
				try
				{
					val = int.Parse(andRemoveAttribute.Value, CultureInfo.InvariantCulture);
				}
				catch (Exception inner)
				{
					throw new ConfigurationErrorsException(SR.GetString("Config_invalid_integer_attribute", new object[]
					{
						andRemoveAttribute.Name
					}), inner, andRemoveAttribute);
				}
			}
			return andRemoveAttribute;
		}

		// Token: 0x06003B98 RID: 15256 RVA: 0x000F60B8 File Offset: 0x000F42B8
		private static XmlNode GetAndRemoveNonNegativeAttributeInternal(XmlNode node, string attrib, bool fRequired, ref int val)
		{
			XmlNode andRemoveIntegerAttributeInternal = HandlerBase.GetAndRemoveIntegerAttributeInternal(node, attrib, fRequired, ref val);
			if (andRemoveIntegerAttributeInternal != null && val < 0)
			{
				throw new ConfigurationErrorsException(SR.GetString("Invalid_nonnegative_integer_attribute", new object[]
				{
					attrib
				}), andRemoveIntegerAttributeInternal);
			}
			return andRemoveIntegerAttributeInternal;
		}

		// Token: 0x06003B99 RID: 15257 RVA: 0x000F60F3 File Offset: 0x000F42F3
		internal static XmlNode GetAndRemoveNonNegativeIntegerAttribute(XmlNode node, string attrib, ref int val)
		{
			return HandlerBase.GetAndRemoveNonNegativeAttributeInternal(node, attrib, false, ref val);
		}

		// Token: 0x06003B9A RID: 15258 RVA: 0x000F6100 File Offset: 0x000F4300
		internal static void CheckForUnrecognizedAttributes(XmlNode node)
		{
			if (node.Attributes.Count != 0)
			{
				throw new ConfigurationErrorsException(SR.GetString("Config_base_unrecognized_attribute", new object[]
				{
					node.Attributes[0].Name
				}), node.Attributes[0]);
			}
		}

		// Token: 0x06003B9B RID: 15259 RVA: 0x000F6150 File Offset: 0x000F4350
		internal static void CheckForNonElement(XmlNode node)
		{
			if (node.NodeType != XmlNodeType.Element)
			{
				throw new ConfigurationErrorsException(SR.GetString("Config_base_elements_only"), node);
			}
		}

		// Token: 0x06003B9C RID: 15260 RVA: 0x000F616C File Offset: 0x000F436C
		internal static bool IsIgnorableAlsoCheckForNonElement(XmlNode node)
		{
			if (node.NodeType == XmlNodeType.Comment || node.NodeType == XmlNodeType.Whitespace)
			{
				return true;
			}
			HandlerBase.CheckForNonElement(node);
			return false;
		}

		// Token: 0x06003B9D RID: 15261 RVA: 0x000F618A File Offset: 0x000F438A
		internal static void CheckForChildNodes(XmlNode node)
		{
			if (node.HasChildNodes)
			{
				throw new ConfigurationErrorsException(SR.GetString("Config_base_no_child_nodes"), node.FirstChild);
			}
		}

		// Token: 0x06003B9E RID: 15262 RVA: 0x000F61AA File Offset: 0x000F43AA
		internal static void ThrowUnrecognizedElement(XmlNode node)
		{
			throw new ConfigurationErrorsException(SR.GetString("Config_base_unrecognized_element"), node);
		}
	}
}
