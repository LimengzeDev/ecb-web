using System;
using System.Collections;
using System.Xml;
using System.Xml.XPath;

namespace System.Web.UI
{
	// Token: 0x02000335 RID: 821
	public sealed class XPathBinder
	{
		// Token: 0x06002605 RID: 9733 RVA: 0x000031C1 File Offset: 0x000013C1
		private XPathBinder()
		{
		}

		// Token: 0x06002606 RID: 9734 RVA: 0x0007D548 File Offset: 0x0007B748
		public static object Eval(object container, string xPath)
		{
			IXmlNamespaceResolver resolver = null;
			return XPathBinder.Eval(container, xPath, resolver);
		}

		// Token: 0x06002607 RID: 9735 RVA: 0x0007D560 File Offset: 0x0007B760
		public static object Eval(object container, string xPath, IXmlNamespaceResolver resolver)
		{
			if (container == null)
			{
				throw new ArgumentNullException("container");
			}
			if (string.IsNullOrEmpty(xPath))
			{
				throw new ArgumentNullException("xPath");
			}
			IXPathNavigable ixpathNavigable = container as IXPathNavigable;
			if (ixpathNavigable == null)
			{
				throw new ArgumentException(SR.GetString("XPathBinder_MustBeIXPathNavigable", new object[]
				{
					container.GetType().FullName
				}));
			}
			XPathNavigator xpathNavigator = ixpathNavigable.CreateNavigator();
			object obj = xpathNavigator.Evaluate(xPath, resolver);
			XPathNodeIterator xpathNodeIterator = obj as XPathNodeIterator;
			if (xpathNodeIterator != null)
			{
				if (xpathNodeIterator.MoveNext())
				{
					obj = xpathNodeIterator.Current.Value;
				}
				else
				{
					obj = null;
				}
			}
			return obj;
		}

		// Token: 0x06002608 RID: 9736 RVA: 0x0007D5EF File Offset: 0x0007B7EF
		public static string Eval(object container, string xPath, string format)
		{
			return XPathBinder.Eval(container, xPath, format, null);
		}

		// Token: 0x06002609 RID: 9737 RVA: 0x0007D5FC File Offset: 0x0007B7FC
		public static string Eval(object container, string xPath, string format, IXmlNamespaceResolver resolver)
		{
			object obj = XPathBinder.Eval(container, xPath, resolver);
			if (obj == null)
			{
				return string.Empty;
			}
			if (string.IsNullOrEmpty(format))
			{
				return obj.ToString();
			}
			return string.Format(format, obj);
		}

		// Token: 0x0600260A RID: 9738 RVA: 0x0007D631 File Offset: 0x0007B831
		public static IEnumerable Select(object container, string xPath)
		{
			return XPathBinder.Select(container, xPath, null);
		}

		// Token: 0x0600260B RID: 9739 RVA: 0x0007D63C File Offset: 0x0007B83C
		public static IEnumerable Select(object container, string xPath, IXmlNamespaceResolver resolver)
		{
			if (container == null)
			{
				throw new ArgumentNullException("container");
			}
			if (string.IsNullOrEmpty(xPath))
			{
				throw new ArgumentNullException("xPath");
			}
			ArrayList arrayList = new ArrayList();
			IXPathNavigable ixpathNavigable = container as IXPathNavigable;
			if (ixpathNavigable == null)
			{
				throw new ArgumentException(SR.GetString("XPathBinder_MustBeIXPathNavigable", new object[]
				{
					container.GetType().FullName
				}));
			}
			XPathNavigator xpathNavigator = ixpathNavigable.CreateNavigator();
			XPathNodeIterator xpathNodeIterator = xpathNavigator.Select(xPath, resolver);
			while (xpathNodeIterator.MoveNext())
			{
				XPathNavigator xpathNavigator2 = xpathNodeIterator.Current;
				IHasXmlNode hasXmlNode = xpathNavigator2 as IHasXmlNode;
				if (hasXmlNode == null)
				{
					throw new InvalidOperationException(SR.GetString("XPathBinder_MustHaveXmlNodes"));
				}
				arrayList.Add(hasXmlNode.GetNode());
			}
			return arrayList;
		}
	}
}
