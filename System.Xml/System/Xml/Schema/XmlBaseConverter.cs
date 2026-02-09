using System;
using System.Collections;
using System.Xml.XPath;

namespace System.Xml.Schema
{
	// Token: 0x020002C1 RID: 705
	internal abstract class XmlBaseConverter : XmlValueConverter
	{
		// Token: 0x06002911 RID: 10513 RVA: 0x000D69F4 File Offset: 0x000D4BF4
		protected XmlBaseConverter(XmlSchemaType schemaType)
		{
			XmlSchemaDatatype datatype = schemaType.Datatype;
			while (schemaType != null && !(schemaType is XmlSchemaSimpleType))
			{
				schemaType = schemaType.BaseXmlSchemaType;
			}
			if (schemaType == null)
			{
				schemaType = XmlSchemaType.GetBuiltInSimpleType(datatype.TypeCode);
			}
			this.schemaType = schemaType;
			this.typeCode = schemaType.TypeCode;
			this.clrTypeDefault = schemaType.Datatype.ValueType;
		}

		// Token: 0x06002912 RID: 10514 RVA: 0x000D6A58 File Offset: 0x000D4C58
		protected XmlBaseConverter(XmlTypeCode typeCode)
		{
			if (typeCode != XmlTypeCode.Item)
			{
				if (typeCode != XmlTypeCode.Node)
				{
					if (typeCode == XmlTypeCode.AnyAtomicType)
					{
						this.clrTypeDefault = XmlBaseConverter.XmlAtomicValueType;
					}
				}
				else
				{
					this.clrTypeDefault = XmlBaseConverter.XPathNavigatorType;
				}
			}
			else
			{
				this.clrTypeDefault = XmlBaseConverter.XPathItemType;
			}
			this.typeCode = typeCode;
		}

		// Token: 0x06002913 RID: 10515 RVA: 0x000D6AA6 File Offset: 0x000D4CA6
		protected XmlBaseConverter(XmlBaseConverter converterAtomic)
		{
			this.schemaType = converterAtomic.schemaType;
			this.typeCode = converterAtomic.typeCode;
			this.clrTypeDefault = Array.CreateInstance(converterAtomic.DefaultClrType, 0).GetType();
		}

		// Token: 0x06002914 RID: 10516 RVA: 0x000D6ADD File Offset: 0x000D4CDD
		protected XmlBaseConverter(XmlBaseConverter converterAtomic, Type clrTypeDefault)
		{
			this.schemaType = converterAtomic.schemaType;
			this.typeCode = converterAtomic.typeCode;
			this.clrTypeDefault = clrTypeDefault;
		}

		// Token: 0x06002915 RID: 10517 RVA: 0x000D6B04 File Offset: 0x000D4D04
		public override bool ToBoolean(bool value)
		{
			return (bool)this.ChangeType(value, XmlBaseConverter.BooleanType, null);
		}

		// Token: 0x06002916 RID: 10518 RVA: 0x000D6B1D File Offset: 0x000D4D1D
		public override bool ToBoolean(DateTime value)
		{
			return (bool)this.ChangeType(value, XmlBaseConverter.BooleanType, null);
		}

		// Token: 0x06002917 RID: 10519 RVA: 0x000D6B36 File Offset: 0x000D4D36
		public override bool ToBoolean(DateTimeOffset value)
		{
			return (bool)this.ChangeType(value, XmlBaseConverter.BooleanType, null);
		}

		// Token: 0x06002918 RID: 10520 RVA: 0x000D6B4F File Offset: 0x000D4D4F
		public override bool ToBoolean(decimal value)
		{
			return (bool)this.ChangeType(value, XmlBaseConverter.BooleanType, null);
		}

		// Token: 0x06002919 RID: 10521 RVA: 0x000D6B68 File Offset: 0x000D4D68
		public override bool ToBoolean(double value)
		{
			return (bool)this.ChangeType(value, XmlBaseConverter.BooleanType, null);
		}

		// Token: 0x0600291A RID: 10522 RVA: 0x000D6B81 File Offset: 0x000D4D81
		public override bool ToBoolean(int value)
		{
			return (bool)this.ChangeType(value, XmlBaseConverter.BooleanType, null);
		}

		// Token: 0x0600291B RID: 10523 RVA: 0x000D6B9A File Offset: 0x000D4D9A
		public override bool ToBoolean(long value)
		{
			return (bool)this.ChangeType(value, XmlBaseConverter.BooleanType, null);
		}

		// Token: 0x0600291C RID: 10524 RVA: 0x000D6BB3 File Offset: 0x000D4DB3
		public override bool ToBoolean(float value)
		{
			return (bool)this.ChangeType(value, XmlBaseConverter.BooleanType, null);
		}

		// Token: 0x0600291D RID: 10525 RVA: 0x000D6BCC File Offset: 0x000D4DCC
		public override bool ToBoolean(string value)
		{
			return (bool)this.ChangeType(value, XmlBaseConverter.BooleanType, null);
		}

		// Token: 0x0600291E RID: 10526 RVA: 0x000D6BE0 File Offset: 0x000D4DE0
		public override bool ToBoolean(object value)
		{
			return (bool)this.ChangeType(value, XmlBaseConverter.BooleanType, null);
		}

		// Token: 0x0600291F RID: 10527 RVA: 0x000D6BF4 File Offset: 0x000D4DF4
		public override DateTime ToDateTime(bool value)
		{
			return (DateTime)this.ChangeType(value, XmlBaseConverter.DateTimeType, null);
		}

		// Token: 0x06002920 RID: 10528 RVA: 0x000D6C0D File Offset: 0x000D4E0D
		public override DateTime ToDateTime(DateTime value)
		{
			return (DateTime)this.ChangeType(value, XmlBaseConverter.DateTimeType, null);
		}

		// Token: 0x06002921 RID: 10529 RVA: 0x000D6C26 File Offset: 0x000D4E26
		public override DateTime ToDateTime(DateTimeOffset value)
		{
			return (DateTime)this.ChangeType(value, XmlBaseConverter.DateTimeType, null);
		}

		// Token: 0x06002922 RID: 10530 RVA: 0x000D6C3F File Offset: 0x000D4E3F
		public override DateTime ToDateTime(decimal value)
		{
			return (DateTime)this.ChangeType(value, XmlBaseConverter.DateTimeType, null);
		}

		// Token: 0x06002923 RID: 10531 RVA: 0x000D6C58 File Offset: 0x000D4E58
		public override DateTime ToDateTime(double value)
		{
			return (DateTime)this.ChangeType(value, XmlBaseConverter.DateTimeType, null);
		}

		// Token: 0x06002924 RID: 10532 RVA: 0x000D6C71 File Offset: 0x000D4E71
		public override DateTime ToDateTime(int value)
		{
			return (DateTime)this.ChangeType(value, XmlBaseConverter.DateTimeType, null);
		}

		// Token: 0x06002925 RID: 10533 RVA: 0x000D6C8A File Offset: 0x000D4E8A
		public override DateTime ToDateTime(long value)
		{
			return (DateTime)this.ChangeType(value, XmlBaseConverter.DateTimeType, null);
		}

		// Token: 0x06002926 RID: 10534 RVA: 0x000D6CA3 File Offset: 0x000D4EA3
		public override DateTime ToDateTime(float value)
		{
			return (DateTime)this.ChangeType(value, XmlBaseConverter.DateTimeType, null);
		}

		// Token: 0x06002927 RID: 10535 RVA: 0x000D6CBC File Offset: 0x000D4EBC
		public override DateTime ToDateTime(string value)
		{
			return (DateTime)this.ChangeType(value, XmlBaseConverter.DateTimeType, null);
		}

		// Token: 0x06002928 RID: 10536 RVA: 0x000D6CD0 File Offset: 0x000D4ED0
		public override DateTime ToDateTime(object value)
		{
			return (DateTime)this.ChangeType(value, XmlBaseConverter.DateTimeType, null);
		}

		// Token: 0x06002929 RID: 10537 RVA: 0x000D6CE4 File Offset: 0x000D4EE4
		public override DateTimeOffset ToDateTimeOffset(bool value)
		{
			return (DateTimeOffset)this.ChangeType(value, XmlBaseConverter.DateTimeOffsetType, null);
		}

		// Token: 0x0600292A RID: 10538 RVA: 0x000D6CFD File Offset: 0x000D4EFD
		public override DateTimeOffset ToDateTimeOffset(DateTime value)
		{
			return (DateTimeOffset)this.ChangeType(value, XmlBaseConverter.DateTimeOffsetType, null);
		}

		// Token: 0x0600292B RID: 10539 RVA: 0x000D6D16 File Offset: 0x000D4F16
		public override DateTimeOffset ToDateTimeOffset(DateTimeOffset value)
		{
			return (DateTimeOffset)this.ChangeType(value, XmlBaseConverter.DateTimeOffsetType, null);
		}

		// Token: 0x0600292C RID: 10540 RVA: 0x000D6D2F File Offset: 0x000D4F2F
		public override DateTimeOffset ToDateTimeOffset(decimal value)
		{
			return (DateTimeOffset)this.ChangeType(value, XmlBaseConverter.DateTimeOffsetType, null);
		}

		// Token: 0x0600292D RID: 10541 RVA: 0x000D6D48 File Offset: 0x000D4F48
		public override DateTimeOffset ToDateTimeOffset(double value)
		{
			return (DateTimeOffset)this.ChangeType(value, XmlBaseConverter.DateTimeOffsetType, null);
		}

		// Token: 0x0600292E RID: 10542 RVA: 0x000D6D61 File Offset: 0x000D4F61
		public override DateTimeOffset ToDateTimeOffset(int value)
		{
			return (DateTimeOffset)this.ChangeType(value, XmlBaseConverter.DateTimeOffsetType, null);
		}

		// Token: 0x0600292F RID: 10543 RVA: 0x000D6D7A File Offset: 0x000D4F7A
		public override DateTimeOffset ToDateTimeOffset(long value)
		{
			return (DateTimeOffset)this.ChangeType(value, XmlBaseConverter.DateTimeOffsetType, null);
		}

		// Token: 0x06002930 RID: 10544 RVA: 0x000D6D93 File Offset: 0x000D4F93
		public override DateTimeOffset ToDateTimeOffset(float value)
		{
			return (DateTimeOffset)this.ChangeType(value, XmlBaseConverter.DateTimeOffsetType, null);
		}

		// Token: 0x06002931 RID: 10545 RVA: 0x000D6DAC File Offset: 0x000D4FAC
		public override DateTimeOffset ToDateTimeOffset(string value)
		{
			return (DateTimeOffset)this.ChangeType(value, XmlBaseConverter.DateTimeOffsetType, null);
		}

		// Token: 0x06002932 RID: 10546 RVA: 0x000D6DC0 File Offset: 0x000D4FC0
		public override DateTimeOffset ToDateTimeOffset(object value)
		{
			return (DateTimeOffset)this.ChangeType(value, XmlBaseConverter.DateTimeOffsetType, null);
		}

		// Token: 0x06002933 RID: 10547 RVA: 0x000D6DD4 File Offset: 0x000D4FD4
		public override decimal ToDecimal(bool value)
		{
			return (decimal)this.ChangeType(value, XmlBaseConverter.DecimalType, null);
		}

		// Token: 0x06002934 RID: 10548 RVA: 0x000D6DED File Offset: 0x000D4FED
		public override decimal ToDecimal(DateTime value)
		{
			return (decimal)this.ChangeType(value, XmlBaseConverter.DecimalType, null);
		}

		// Token: 0x06002935 RID: 10549 RVA: 0x000D6E06 File Offset: 0x000D5006
		public override decimal ToDecimal(DateTimeOffset value)
		{
			return (decimal)this.ChangeType(value, XmlBaseConverter.DecimalType, null);
		}

		// Token: 0x06002936 RID: 10550 RVA: 0x000D6E1F File Offset: 0x000D501F
		public override decimal ToDecimal(decimal value)
		{
			return (decimal)this.ChangeType(value, XmlBaseConverter.DecimalType, null);
		}

		// Token: 0x06002937 RID: 10551 RVA: 0x000D6E38 File Offset: 0x000D5038
		public override decimal ToDecimal(double value)
		{
			return (decimal)this.ChangeType(value, XmlBaseConverter.DecimalType, null);
		}

		// Token: 0x06002938 RID: 10552 RVA: 0x000D6E51 File Offset: 0x000D5051
		public override decimal ToDecimal(int value)
		{
			return (decimal)this.ChangeType(value, XmlBaseConverter.DecimalType, null);
		}

		// Token: 0x06002939 RID: 10553 RVA: 0x000D6E6A File Offset: 0x000D506A
		public override decimal ToDecimal(long value)
		{
			return (decimal)this.ChangeType(value, XmlBaseConverter.DecimalType, null);
		}

		// Token: 0x0600293A RID: 10554 RVA: 0x000D6E83 File Offset: 0x000D5083
		public override decimal ToDecimal(float value)
		{
			return (decimal)this.ChangeType(value, XmlBaseConverter.DecimalType, null);
		}

		// Token: 0x0600293B RID: 10555 RVA: 0x000D6E9C File Offset: 0x000D509C
		public override decimal ToDecimal(string value)
		{
			return (decimal)this.ChangeType(value, XmlBaseConverter.DecimalType, null);
		}

		// Token: 0x0600293C RID: 10556 RVA: 0x000D6EB0 File Offset: 0x000D50B0
		public override decimal ToDecimal(object value)
		{
			return (decimal)this.ChangeType(value, XmlBaseConverter.DecimalType, null);
		}

		// Token: 0x0600293D RID: 10557 RVA: 0x000D6EC4 File Offset: 0x000D50C4
		public override double ToDouble(bool value)
		{
			return (double)this.ChangeType(value, XmlBaseConverter.DoubleType, null);
		}

		// Token: 0x0600293E RID: 10558 RVA: 0x000D6EDD File Offset: 0x000D50DD
		public override double ToDouble(DateTime value)
		{
			return (double)this.ChangeType(value, XmlBaseConverter.DoubleType, null);
		}

		// Token: 0x0600293F RID: 10559 RVA: 0x000D6EF6 File Offset: 0x000D50F6
		public override double ToDouble(DateTimeOffset value)
		{
			return (double)this.ChangeType(value, XmlBaseConverter.DoubleType, null);
		}

		// Token: 0x06002940 RID: 10560 RVA: 0x000D6F0F File Offset: 0x000D510F
		public override double ToDouble(decimal value)
		{
			return (double)this.ChangeType(value, XmlBaseConverter.DoubleType, null);
		}

		// Token: 0x06002941 RID: 10561 RVA: 0x000D6F28 File Offset: 0x000D5128
		public override double ToDouble(double value)
		{
			return (double)this.ChangeType(value, XmlBaseConverter.DoubleType, null);
		}

		// Token: 0x06002942 RID: 10562 RVA: 0x000D6F41 File Offset: 0x000D5141
		public override double ToDouble(int value)
		{
			return (double)this.ChangeType(value, XmlBaseConverter.DoubleType, null);
		}

		// Token: 0x06002943 RID: 10563 RVA: 0x000D6F5A File Offset: 0x000D515A
		public override double ToDouble(long value)
		{
			return (double)this.ChangeType(value, XmlBaseConverter.DoubleType, null);
		}

		// Token: 0x06002944 RID: 10564 RVA: 0x000D6F73 File Offset: 0x000D5173
		public override double ToDouble(float value)
		{
			return (double)this.ChangeType(value, XmlBaseConverter.DoubleType, null);
		}

		// Token: 0x06002945 RID: 10565 RVA: 0x000D6F8C File Offset: 0x000D518C
		public override double ToDouble(string value)
		{
			return (double)this.ChangeType(value, XmlBaseConverter.DoubleType, null);
		}

		// Token: 0x06002946 RID: 10566 RVA: 0x000D6FA0 File Offset: 0x000D51A0
		public override double ToDouble(object value)
		{
			return (double)this.ChangeType(value, XmlBaseConverter.DoubleType, null);
		}

		// Token: 0x06002947 RID: 10567 RVA: 0x000D6FB4 File Offset: 0x000D51B4
		public override int ToInt32(bool value)
		{
			return (int)this.ChangeType(value, XmlBaseConverter.Int32Type, null);
		}

		// Token: 0x06002948 RID: 10568 RVA: 0x000D6FCD File Offset: 0x000D51CD
		public override int ToInt32(DateTime value)
		{
			return (int)this.ChangeType(value, XmlBaseConverter.Int32Type, null);
		}

		// Token: 0x06002949 RID: 10569 RVA: 0x000D6FE6 File Offset: 0x000D51E6
		public override int ToInt32(DateTimeOffset value)
		{
			return (int)this.ChangeType(value, XmlBaseConverter.Int32Type, null);
		}

		// Token: 0x0600294A RID: 10570 RVA: 0x000D6FFF File Offset: 0x000D51FF
		public override int ToInt32(decimal value)
		{
			return (int)this.ChangeType(value, XmlBaseConverter.Int32Type, null);
		}

		// Token: 0x0600294B RID: 10571 RVA: 0x000D7018 File Offset: 0x000D5218
		public override int ToInt32(double value)
		{
			return (int)this.ChangeType(value, XmlBaseConverter.Int32Type, null);
		}

		// Token: 0x0600294C RID: 10572 RVA: 0x000D7031 File Offset: 0x000D5231
		public override int ToInt32(int value)
		{
			return (int)this.ChangeType(value, XmlBaseConverter.Int32Type, null);
		}

		// Token: 0x0600294D RID: 10573 RVA: 0x000D704A File Offset: 0x000D524A
		public override int ToInt32(long value)
		{
			return (int)this.ChangeType(value, XmlBaseConverter.Int32Type, null);
		}

		// Token: 0x0600294E RID: 10574 RVA: 0x000D7063 File Offset: 0x000D5263
		public override int ToInt32(float value)
		{
			return (int)this.ChangeType(value, XmlBaseConverter.Int32Type, null);
		}

		// Token: 0x0600294F RID: 10575 RVA: 0x000D707C File Offset: 0x000D527C
		public override int ToInt32(string value)
		{
			return (int)this.ChangeType(value, XmlBaseConverter.Int32Type, null);
		}

		// Token: 0x06002950 RID: 10576 RVA: 0x000D7090 File Offset: 0x000D5290
		public override int ToInt32(object value)
		{
			return (int)this.ChangeType(value, XmlBaseConverter.Int32Type, null);
		}

		// Token: 0x06002951 RID: 10577 RVA: 0x000D70A4 File Offset: 0x000D52A4
		public override long ToInt64(bool value)
		{
			return (long)this.ChangeType(value, XmlBaseConverter.Int64Type, null);
		}

		// Token: 0x06002952 RID: 10578 RVA: 0x000D70BD File Offset: 0x000D52BD
		public override long ToInt64(DateTime value)
		{
			return (long)this.ChangeType(value, XmlBaseConverter.Int64Type, null);
		}

		// Token: 0x06002953 RID: 10579 RVA: 0x000D70D6 File Offset: 0x000D52D6
		public override long ToInt64(DateTimeOffset value)
		{
			return (long)this.ChangeType(value, XmlBaseConverter.Int64Type, null);
		}

		// Token: 0x06002954 RID: 10580 RVA: 0x000D70EF File Offset: 0x000D52EF
		public override long ToInt64(decimal value)
		{
			return (long)this.ChangeType(value, XmlBaseConverter.Int64Type, null);
		}

		// Token: 0x06002955 RID: 10581 RVA: 0x000D7108 File Offset: 0x000D5308
		public override long ToInt64(double value)
		{
			return (long)this.ChangeType(value, XmlBaseConverter.Int64Type, null);
		}

		// Token: 0x06002956 RID: 10582 RVA: 0x000D7121 File Offset: 0x000D5321
		public override long ToInt64(int value)
		{
			return (long)this.ChangeType(value, XmlBaseConverter.Int64Type, null);
		}

		// Token: 0x06002957 RID: 10583 RVA: 0x000D713A File Offset: 0x000D533A
		public override long ToInt64(long value)
		{
			return (long)this.ChangeType(value, XmlBaseConverter.Int64Type, null);
		}

		// Token: 0x06002958 RID: 10584 RVA: 0x000D7153 File Offset: 0x000D5353
		public override long ToInt64(float value)
		{
			return (long)this.ChangeType(value, XmlBaseConverter.Int64Type, null);
		}

		// Token: 0x06002959 RID: 10585 RVA: 0x000D716C File Offset: 0x000D536C
		public override long ToInt64(string value)
		{
			return (long)this.ChangeType(value, XmlBaseConverter.Int64Type, null);
		}

		// Token: 0x0600295A RID: 10586 RVA: 0x000D7180 File Offset: 0x000D5380
		public override long ToInt64(object value)
		{
			return (long)this.ChangeType(value, XmlBaseConverter.Int64Type, null);
		}

		// Token: 0x0600295B RID: 10587 RVA: 0x000D7194 File Offset: 0x000D5394
		public override float ToSingle(bool value)
		{
			return (float)this.ChangeType(value, XmlBaseConverter.SingleType, null);
		}

		// Token: 0x0600295C RID: 10588 RVA: 0x000D71AD File Offset: 0x000D53AD
		public override float ToSingle(DateTime value)
		{
			return (float)this.ChangeType(value, XmlBaseConverter.SingleType, null);
		}

		// Token: 0x0600295D RID: 10589 RVA: 0x000D71C6 File Offset: 0x000D53C6
		public override float ToSingle(DateTimeOffset value)
		{
			return (float)this.ChangeType(value, XmlBaseConverter.SingleType, null);
		}

		// Token: 0x0600295E RID: 10590 RVA: 0x000D71DF File Offset: 0x000D53DF
		public override float ToSingle(decimal value)
		{
			return (float)this.ChangeType(value, XmlBaseConverter.SingleType, null);
		}

		// Token: 0x0600295F RID: 10591 RVA: 0x000D71F8 File Offset: 0x000D53F8
		public override float ToSingle(double value)
		{
			return (float)this.ChangeType(value, XmlBaseConverter.SingleType, null);
		}

		// Token: 0x06002960 RID: 10592 RVA: 0x000D7211 File Offset: 0x000D5411
		public override float ToSingle(int value)
		{
			return (float)this.ChangeType(value, XmlBaseConverter.SingleType, null);
		}

		// Token: 0x06002961 RID: 10593 RVA: 0x000D722A File Offset: 0x000D542A
		public override float ToSingle(long value)
		{
			return (float)this.ChangeType(value, XmlBaseConverter.SingleType, null);
		}

		// Token: 0x06002962 RID: 10594 RVA: 0x000D7243 File Offset: 0x000D5443
		public override float ToSingle(float value)
		{
			return (float)this.ChangeType(value, XmlBaseConverter.SingleType, null);
		}

		// Token: 0x06002963 RID: 10595 RVA: 0x000D725C File Offset: 0x000D545C
		public override float ToSingle(string value)
		{
			return (float)this.ChangeType(value, XmlBaseConverter.SingleType, null);
		}

		// Token: 0x06002964 RID: 10596 RVA: 0x000D7270 File Offset: 0x000D5470
		public override float ToSingle(object value)
		{
			return (float)this.ChangeType(value, XmlBaseConverter.SingleType, null);
		}

		// Token: 0x06002965 RID: 10597 RVA: 0x000D7284 File Offset: 0x000D5484
		public override string ToString(bool value)
		{
			return (string)this.ChangeType(value, XmlBaseConverter.StringType, null);
		}

		// Token: 0x06002966 RID: 10598 RVA: 0x000D729D File Offset: 0x000D549D
		public override string ToString(DateTime value)
		{
			return (string)this.ChangeType(value, XmlBaseConverter.StringType, null);
		}

		// Token: 0x06002967 RID: 10599 RVA: 0x000D72B6 File Offset: 0x000D54B6
		public override string ToString(DateTimeOffset value)
		{
			return (string)this.ChangeType(value, XmlBaseConverter.StringType, null);
		}

		// Token: 0x06002968 RID: 10600 RVA: 0x000D72CF File Offset: 0x000D54CF
		public override string ToString(decimal value)
		{
			return (string)this.ChangeType(value, XmlBaseConverter.StringType, null);
		}

		// Token: 0x06002969 RID: 10601 RVA: 0x000D72E8 File Offset: 0x000D54E8
		public override string ToString(double value)
		{
			return (string)this.ChangeType(value, XmlBaseConverter.StringType, null);
		}

		// Token: 0x0600296A RID: 10602 RVA: 0x000D7301 File Offset: 0x000D5501
		public override string ToString(int value)
		{
			return (string)this.ChangeType(value, XmlBaseConverter.StringType, null);
		}

		// Token: 0x0600296B RID: 10603 RVA: 0x000D731A File Offset: 0x000D551A
		public override string ToString(long value)
		{
			return (string)this.ChangeType(value, XmlBaseConverter.StringType, null);
		}

		// Token: 0x0600296C RID: 10604 RVA: 0x000D7333 File Offset: 0x000D5533
		public override string ToString(float value)
		{
			return (string)this.ChangeType(value, XmlBaseConverter.StringType, null);
		}

		// Token: 0x0600296D RID: 10605 RVA: 0x000D734C File Offset: 0x000D554C
		public override string ToString(string value, IXmlNamespaceResolver nsResolver)
		{
			return (string)this.ChangeType(value, XmlBaseConverter.StringType, nsResolver);
		}

		// Token: 0x0600296E RID: 10606 RVA: 0x000D7360 File Offset: 0x000D5560
		public override string ToString(object value, IXmlNamespaceResolver nsResolver)
		{
			return (string)this.ChangeType(value, XmlBaseConverter.StringType, nsResolver);
		}

		// Token: 0x0600296F RID: 10607 RVA: 0x000D7374 File Offset: 0x000D5574
		public override string ToString(string value)
		{
			return this.ToString(value, null);
		}

		// Token: 0x06002970 RID: 10608 RVA: 0x000D737E File Offset: 0x000D557E
		public override string ToString(object value)
		{
			return this.ToString(value, null);
		}

		// Token: 0x06002971 RID: 10609 RVA: 0x000D7388 File Offset: 0x000D5588
		public override object ChangeType(bool value, Type destinationType)
		{
			return this.ChangeType(value, destinationType, null);
		}

		// Token: 0x06002972 RID: 10610 RVA: 0x000D7398 File Offset: 0x000D5598
		public override object ChangeType(DateTime value, Type destinationType)
		{
			return this.ChangeType(value, destinationType, null);
		}

		// Token: 0x06002973 RID: 10611 RVA: 0x000D73A8 File Offset: 0x000D55A8
		public override object ChangeType(DateTimeOffset value, Type destinationType)
		{
			return this.ChangeType(value, destinationType, null);
		}

		// Token: 0x06002974 RID: 10612 RVA: 0x000D73B8 File Offset: 0x000D55B8
		public override object ChangeType(decimal value, Type destinationType)
		{
			return this.ChangeType(value, destinationType, null);
		}

		// Token: 0x06002975 RID: 10613 RVA: 0x000D73C8 File Offset: 0x000D55C8
		public override object ChangeType(double value, Type destinationType)
		{
			return this.ChangeType(value, destinationType, null);
		}

		// Token: 0x06002976 RID: 10614 RVA: 0x000D73D8 File Offset: 0x000D55D8
		public override object ChangeType(int value, Type destinationType)
		{
			return this.ChangeType(value, destinationType, null);
		}

		// Token: 0x06002977 RID: 10615 RVA: 0x000D73E8 File Offset: 0x000D55E8
		public override object ChangeType(long value, Type destinationType)
		{
			return this.ChangeType(value, destinationType, null);
		}

		// Token: 0x06002978 RID: 10616 RVA: 0x000D73F8 File Offset: 0x000D55F8
		public override object ChangeType(float value, Type destinationType)
		{
			return this.ChangeType(value, destinationType, null);
		}

		// Token: 0x06002979 RID: 10617 RVA: 0x000D7408 File Offset: 0x000D5608
		public override object ChangeType(string value, Type destinationType, IXmlNamespaceResolver nsResolver)
		{
			return this.ChangeType(value, destinationType, nsResolver);
		}

		// Token: 0x0600297A RID: 10618 RVA: 0x000D7413 File Offset: 0x000D5613
		public override object ChangeType(string value, Type destinationType)
		{
			return this.ChangeType(value, destinationType, null);
		}

		// Token: 0x0600297B RID: 10619 RVA: 0x000D741E File Offset: 0x000D561E
		public override object ChangeType(object value, Type destinationType)
		{
			return this.ChangeType(value, destinationType, null);
		}

		// Token: 0x17000961 RID: 2401
		// (get) Token: 0x0600297C RID: 10620 RVA: 0x000D7429 File Offset: 0x000D5629
		protected XmlSchemaType SchemaType
		{
			get
			{
				return this.schemaType;
			}
		}

		// Token: 0x17000962 RID: 2402
		// (get) Token: 0x0600297D RID: 10621 RVA: 0x000D7431 File Offset: 0x000D5631
		protected XmlTypeCode TypeCode
		{
			get
			{
				return this.typeCode;
			}
		}

		// Token: 0x17000963 RID: 2403
		// (get) Token: 0x0600297E RID: 10622 RVA: 0x000D743C File Offset: 0x000D563C
		protected string XmlTypeName
		{
			get
			{
				XmlSchemaType baseXmlSchemaType = this.schemaType;
				if (baseXmlSchemaType != null)
				{
					while (baseXmlSchemaType.QualifiedName.IsEmpty)
					{
						baseXmlSchemaType = baseXmlSchemaType.BaseXmlSchemaType;
					}
					return XmlBaseConverter.QNameToString(baseXmlSchemaType.QualifiedName);
				}
				if (this.typeCode == XmlTypeCode.Node)
				{
					return "node";
				}
				if (this.typeCode == XmlTypeCode.AnyAtomicType)
				{
					return "xdt:anyAtomicType";
				}
				return "item";
			}
		}

		// Token: 0x17000964 RID: 2404
		// (get) Token: 0x0600297F RID: 10623 RVA: 0x000D7499 File Offset: 0x000D5699
		protected Type DefaultClrType
		{
			get
			{
				return this.clrTypeDefault;
			}
		}

		// Token: 0x06002980 RID: 10624 RVA: 0x000D74A1 File Offset: 0x000D56A1
		protected static bool IsDerivedFrom(Type derivedType, Type baseType)
		{
			while (derivedType != null)
			{
				if (derivedType == baseType)
				{
					return true;
				}
				derivedType = derivedType.BaseType;
			}
			return false;
		}

		// Token: 0x06002981 RID: 10625 RVA: 0x000D74C4 File Offset: 0x000D56C4
		protected Exception CreateInvalidClrMappingException(Type sourceType, Type destinationType)
		{
			if (sourceType == destinationType)
			{
				return new InvalidCastException(Res.GetString("XmlConvert_TypeBadMapping", new object[]
				{
					this.XmlTypeName,
					sourceType.Name
				}));
			}
			return new InvalidCastException(Res.GetString("XmlConvert_TypeBadMapping2", new object[]
			{
				this.XmlTypeName,
				sourceType.Name,
				destinationType.Name
			}));
		}

		// Token: 0x06002982 RID: 10626 RVA: 0x000D7534 File Offset: 0x000D5734
		protected static string QNameToString(XmlQualifiedName name)
		{
			if (name.Namespace.Length == 0)
			{
				return name.Name;
			}
			if (name.Namespace == "http://www.w3.org/2001/XMLSchema")
			{
				return "xs:" + name.Name;
			}
			if (name.Namespace == "http://www.w3.org/2003/11/xpath-datatypes")
			{
				return "xdt:" + name.Name;
			}
			return "{" + name.Namespace + "}" + name.Name;
		}

		// Token: 0x06002983 RID: 10627 RVA: 0x000D75B6 File Offset: 0x000D57B6
		protected virtual object ChangeListType(object value, Type destinationType, IXmlNamespaceResolver nsResolver)
		{
			throw this.CreateInvalidClrMappingException(value.GetType(), destinationType);
		}

		// Token: 0x06002984 RID: 10628 RVA: 0x000D75C5 File Offset: 0x000D57C5
		protected static byte[] StringToBase64Binary(string value)
		{
			return Convert.FromBase64String(XmlConvert.TrimString(value));
		}

		// Token: 0x06002985 RID: 10629 RVA: 0x000D75D2 File Offset: 0x000D57D2
		protected static DateTime StringToDate(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.Date);
		}

		// Token: 0x06002986 RID: 10630 RVA: 0x000D75E0 File Offset: 0x000D57E0
		protected static DateTime StringToDateTime(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.DateTime);
		}

		// Token: 0x06002987 RID: 10631 RVA: 0x000D75F0 File Offset: 0x000D57F0
		protected static TimeSpan StringToDayTimeDuration(string value)
		{
			return new XsdDuration(value, XsdDuration.DurationType.DayTimeDuration).ToTimeSpan(XsdDuration.DurationType.DayTimeDuration);
		}

		// Token: 0x06002988 RID: 10632 RVA: 0x000D7610 File Offset: 0x000D5810
		protected static TimeSpan StringToDuration(string value)
		{
			return new XsdDuration(value, XsdDuration.DurationType.Duration).ToTimeSpan(XsdDuration.DurationType.Duration);
		}

		// Token: 0x06002989 RID: 10633 RVA: 0x000D762D File Offset: 0x000D582D
		protected static DateTime StringToGDay(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GDay);
		}

		// Token: 0x0600298A RID: 10634 RVA: 0x000D763C File Offset: 0x000D583C
		protected static DateTime StringToGMonth(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GMonth);
		}

		// Token: 0x0600298B RID: 10635 RVA: 0x000D764E File Offset: 0x000D584E
		protected static DateTime StringToGMonthDay(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GMonthDay);
		}

		// Token: 0x0600298C RID: 10636 RVA: 0x000D765D File Offset: 0x000D585D
		protected static DateTime StringToGYear(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GYear);
		}

		// Token: 0x0600298D RID: 10637 RVA: 0x000D766C File Offset: 0x000D586C
		protected static DateTime StringToGYearMonth(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GYearMonth);
		}

		// Token: 0x0600298E RID: 10638 RVA: 0x000D767A File Offset: 0x000D587A
		protected static DateTimeOffset StringToDateOffset(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.Date);
		}

		// Token: 0x0600298F RID: 10639 RVA: 0x000D7688 File Offset: 0x000D5888
		protected static DateTimeOffset StringToDateTimeOffset(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.DateTime);
		}

		// Token: 0x06002990 RID: 10640 RVA: 0x000D7696 File Offset: 0x000D5896
		protected static DateTimeOffset StringToGDayOffset(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GDay);
		}

		// Token: 0x06002991 RID: 10641 RVA: 0x000D76A5 File Offset: 0x000D58A5
		protected static DateTimeOffset StringToGMonthOffset(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GMonth);
		}

		// Token: 0x06002992 RID: 10642 RVA: 0x000D76B7 File Offset: 0x000D58B7
		protected static DateTimeOffset StringToGMonthDayOffset(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GMonthDay);
		}

		// Token: 0x06002993 RID: 10643 RVA: 0x000D76C6 File Offset: 0x000D58C6
		protected static DateTimeOffset StringToGYearOffset(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GYear);
		}

		// Token: 0x06002994 RID: 10644 RVA: 0x000D76D5 File Offset: 0x000D58D5
		protected static DateTimeOffset StringToGYearMonthOffset(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GYearMonth);
		}

		// Token: 0x06002995 RID: 10645 RVA: 0x000D76E4 File Offset: 0x000D58E4
		protected static byte[] StringToHexBinary(string value)
		{
			byte[] result;
			try
			{
				result = XmlConvert.FromBinHexString(XmlConvert.TrimString(value), false);
			}
			catch (XmlException ex)
			{
				throw new FormatException(ex.Message);
			}
			return result;
		}

		// Token: 0x06002996 RID: 10646 RVA: 0x000D7720 File Offset: 0x000D5920
		protected static XmlQualifiedName StringToQName(string value, IXmlNamespaceResolver nsResolver)
		{
			value = value.Trim();
			string text;
			string name;
			try
			{
				ValidateNames.ParseQNameThrow(value, out text, out name);
			}
			catch (XmlException ex)
			{
				throw new FormatException(ex.Message);
			}
			if (nsResolver == null)
			{
				throw new InvalidCastException(Res.GetString("XmlConvert_TypeNoNamespace", new object[]
				{
					value,
					text
				}));
			}
			string text2 = nsResolver.LookupNamespace(text);
			if (text2 == null)
			{
				throw new InvalidCastException(Res.GetString("XmlConvert_TypeNoNamespace", new object[]
				{
					value,
					text
				}));
			}
			return new XmlQualifiedName(name, text2);
		}

		// Token: 0x06002997 RID: 10647 RVA: 0x000D77B0 File Offset: 0x000D59B0
		protected static DateTime StringToTime(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.Time);
		}

		// Token: 0x06002998 RID: 10648 RVA: 0x000D77BE File Offset: 0x000D59BE
		protected static DateTimeOffset StringToTimeOffset(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.Time);
		}

		// Token: 0x06002999 RID: 10649 RVA: 0x000D77CC File Offset: 0x000D59CC
		protected static TimeSpan StringToYearMonthDuration(string value)
		{
			return new XsdDuration(value, XsdDuration.DurationType.YearMonthDuration).ToTimeSpan(XsdDuration.DurationType.YearMonthDuration);
		}

		// Token: 0x0600299A RID: 10650 RVA: 0x000D77E9 File Offset: 0x000D59E9
		protected static string AnyUriToString(Uri value)
		{
			return value.OriginalString;
		}

		// Token: 0x0600299B RID: 10651 RVA: 0x000D77F1 File Offset: 0x000D59F1
		protected static string Base64BinaryToString(byte[] value)
		{
			return Convert.ToBase64String(value);
		}

		// Token: 0x0600299C RID: 10652 RVA: 0x000D77FC File Offset: 0x000D59FC
		protected static string DateToString(DateTime value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.Date).ToString();
		}

		// Token: 0x0600299D RID: 10653 RVA: 0x000D7820 File Offset: 0x000D5A20
		protected static string DateTimeToString(DateTime value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.DateTime).ToString();
		}

		// Token: 0x0600299E RID: 10654 RVA: 0x000D7844 File Offset: 0x000D5A44
		protected static string DayTimeDurationToString(TimeSpan value)
		{
			return new XsdDuration(value, XsdDuration.DurationType.DayTimeDuration).ToString(XsdDuration.DurationType.DayTimeDuration);
		}

		// Token: 0x0600299F RID: 10655 RVA: 0x000D7864 File Offset: 0x000D5A64
		protected static string DurationToString(TimeSpan value)
		{
			return new XsdDuration(value, XsdDuration.DurationType.Duration).ToString(XsdDuration.DurationType.Duration);
		}

		// Token: 0x060029A0 RID: 10656 RVA: 0x000D7884 File Offset: 0x000D5A84
		protected static string GDayToString(DateTime value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GDay).ToString();
		}

		// Token: 0x060029A1 RID: 10657 RVA: 0x000D78A8 File Offset: 0x000D5AA8
		protected static string GMonthToString(DateTime value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GMonth).ToString();
		}

		// Token: 0x060029A2 RID: 10658 RVA: 0x000D78D0 File Offset: 0x000D5AD0
		protected static string GMonthDayToString(DateTime value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GMonthDay).ToString();
		}

		// Token: 0x060029A3 RID: 10659 RVA: 0x000D78F4 File Offset: 0x000D5AF4
		protected static string GYearToString(DateTime value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GYear).ToString();
		}

		// Token: 0x060029A4 RID: 10660 RVA: 0x000D7918 File Offset: 0x000D5B18
		protected static string GYearMonthToString(DateTime value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GYearMonth).ToString();
		}

		// Token: 0x060029A5 RID: 10661 RVA: 0x000D793C File Offset: 0x000D5B3C
		protected static string DateOffsetToString(DateTimeOffset value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.Date).ToString();
		}

		// Token: 0x060029A6 RID: 10662 RVA: 0x000D7960 File Offset: 0x000D5B60
		protected static string DateTimeOffsetToString(DateTimeOffset value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.DateTime).ToString();
		}

		// Token: 0x060029A7 RID: 10663 RVA: 0x000D7984 File Offset: 0x000D5B84
		protected static string GDayOffsetToString(DateTimeOffset value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GDay).ToString();
		}

		// Token: 0x060029A8 RID: 10664 RVA: 0x000D79A8 File Offset: 0x000D5BA8
		protected static string GMonthOffsetToString(DateTimeOffset value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GMonth).ToString();
		}

		// Token: 0x060029A9 RID: 10665 RVA: 0x000D79D0 File Offset: 0x000D5BD0
		protected static string GMonthDayOffsetToString(DateTimeOffset value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GMonthDay).ToString();
		}

		// Token: 0x060029AA RID: 10666 RVA: 0x000D79F4 File Offset: 0x000D5BF4
		protected static string GYearOffsetToString(DateTimeOffset value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GYear).ToString();
		}

		// Token: 0x060029AB RID: 10667 RVA: 0x000D7A18 File Offset: 0x000D5C18
		protected static string GYearMonthOffsetToString(DateTimeOffset value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GYearMonth).ToString();
		}

		// Token: 0x060029AC RID: 10668 RVA: 0x000D7A3C File Offset: 0x000D5C3C
		protected static string QNameToString(XmlQualifiedName qname, IXmlNamespaceResolver nsResolver)
		{
			if (nsResolver == null)
			{
				return "{" + qname.Namespace + "}" + qname.Name;
			}
			string text = nsResolver.LookupPrefix(qname.Namespace);
			if (text == null)
			{
				throw new InvalidCastException(Res.GetString("XmlConvert_TypeNoPrefix", new object[]
				{
					qname.ToString(),
					qname.Namespace
				}));
			}
			if (text.Length == 0)
			{
				return qname.Name;
			}
			return text + ":" + qname.Name;
		}

		// Token: 0x060029AD RID: 10669 RVA: 0x000D7AC0 File Offset: 0x000D5CC0
		protected static string TimeToString(DateTime value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.Time).ToString();
		}

		// Token: 0x060029AE RID: 10670 RVA: 0x000D7AE4 File Offset: 0x000D5CE4
		protected static string TimeOffsetToString(DateTimeOffset value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.Time).ToString();
		}

		// Token: 0x060029AF RID: 10671 RVA: 0x000D7B08 File Offset: 0x000D5D08
		protected static string YearMonthDurationToString(TimeSpan value)
		{
			return new XsdDuration(value, XsdDuration.DurationType.YearMonthDuration).ToString(XsdDuration.DurationType.YearMonthDuration);
		}

		// Token: 0x060029B0 RID: 10672 RVA: 0x000D7B25 File Offset: 0x000D5D25
		internal static DateTime DateTimeOffsetToDateTime(DateTimeOffset value)
		{
			return value.LocalDateTime;
		}

		// Token: 0x060029B1 RID: 10673 RVA: 0x000D7B30 File Offset: 0x000D5D30
		internal static int DecimalToInt32(decimal value)
		{
			if (value < -2147483648m || value > 2147483647m)
			{
				throw new OverflowException(Res.GetString("XmlConvert_Overflow", new string[]
				{
					XmlConvert.ToString(value),
					"Int32"
				}));
			}
			return (int)value;
		}

		// Token: 0x060029B2 RID: 10674 RVA: 0x000D7B90 File Offset: 0x000D5D90
		protected static long DecimalToInt64(decimal value)
		{
			if (value < -9223372036854775808m || value > 9223372036854775807m)
			{
				throw new OverflowException(Res.GetString("XmlConvert_Overflow", new string[]
				{
					XmlConvert.ToString(value),
					"Int64"
				}));
			}
			return (long)value;
		}

		// Token: 0x060029B3 RID: 10675 RVA: 0x000D7BF8 File Offset: 0x000D5DF8
		protected static ulong DecimalToUInt64(decimal value)
		{
			if (value < 0m || value > 18446744073709551615m)
			{
				throw new OverflowException(Res.GetString("XmlConvert_Overflow", new string[]
				{
					XmlConvert.ToString(value),
					"UInt64"
				}));
			}
			return (ulong)value;
		}

		// Token: 0x060029B4 RID: 10676 RVA: 0x000D7C4E File Offset: 0x000D5E4E
		protected static byte Int32ToByte(int value)
		{
			if (value < 0 || value > 255)
			{
				throw new OverflowException(Res.GetString("XmlConvert_Overflow", new string[]
				{
					XmlConvert.ToString(value),
					"Byte"
				}));
			}
			return (byte)value;
		}

		// Token: 0x060029B5 RID: 10677 RVA: 0x000D7C85 File Offset: 0x000D5E85
		protected static short Int32ToInt16(int value)
		{
			if (value < -32768 || value > 32767)
			{
				throw new OverflowException(Res.GetString("XmlConvert_Overflow", new string[]
				{
					XmlConvert.ToString(value),
					"Int16"
				}));
			}
			return (short)value;
		}

		// Token: 0x060029B6 RID: 10678 RVA: 0x000D7CC0 File Offset: 0x000D5EC0
		protected static sbyte Int32ToSByte(int value)
		{
			if (value < -128 || value > 127)
			{
				throw new OverflowException(Res.GetString("XmlConvert_Overflow", new string[]
				{
					XmlConvert.ToString(value),
					"SByte"
				}));
			}
			return (sbyte)value;
		}

		// Token: 0x060029B7 RID: 10679 RVA: 0x000D7CF5 File Offset: 0x000D5EF5
		protected static ushort Int32ToUInt16(int value)
		{
			if (value < 0 || value > 65535)
			{
				throw new OverflowException(Res.GetString("XmlConvert_Overflow", new string[]
				{
					XmlConvert.ToString(value),
					"UInt16"
				}));
			}
			return (ushort)value;
		}

		// Token: 0x060029B8 RID: 10680 RVA: 0x000D7D2C File Offset: 0x000D5F2C
		protected static int Int64ToInt32(long value)
		{
			if (value < -2147483648L || value > 2147483647L)
			{
				throw new OverflowException(Res.GetString("XmlConvert_Overflow", new string[]
				{
					XmlConvert.ToString(value),
					"Int32"
				}));
			}
			return (int)value;
		}

		// Token: 0x060029B9 RID: 10681 RVA: 0x000D7D69 File Offset: 0x000D5F69
		protected static uint Int64ToUInt32(long value)
		{
			if (value < 0L || value > (long)((ulong)-1))
			{
				throw new OverflowException(Res.GetString("XmlConvert_Overflow", new string[]
				{
					XmlConvert.ToString(value),
					"UInt32"
				}));
			}
			return (uint)value;
		}

		// Token: 0x060029BA RID: 10682 RVA: 0x000D7D9E File Offset: 0x000D5F9E
		protected static DateTime UntypedAtomicToDateTime(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.AllXsd);
		}

		// Token: 0x060029BB RID: 10683 RVA: 0x000D7DB0 File Offset: 0x000D5FB0
		protected static DateTimeOffset UntypedAtomicToDateTimeOffset(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.AllXsd);
		}

		// Token: 0x040011F7 RID: 4599
		private XmlSchemaType schemaType;

		// Token: 0x040011F8 RID: 4600
		private XmlTypeCode typeCode;

		// Token: 0x040011F9 RID: 4601
		private Type clrTypeDefault;

		// Token: 0x040011FA RID: 4602
		protected static readonly Type ICollectionType = typeof(ICollection);

		// Token: 0x040011FB RID: 4603
		protected static readonly Type IEnumerableType = typeof(IEnumerable);

		// Token: 0x040011FC RID: 4604
		protected static readonly Type IListType = typeof(IList);

		// Token: 0x040011FD RID: 4605
		protected static readonly Type ObjectArrayType = typeof(object[]);

		// Token: 0x040011FE RID: 4606
		protected static readonly Type StringArrayType = typeof(string[]);

		// Token: 0x040011FF RID: 4607
		protected static readonly Type XmlAtomicValueArrayType = typeof(XmlAtomicValue[]);

		// Token: 0x04001200 RID: 4608
		protected static readonly Type DecimalType = typeof(decimal);

		// Token: 0x04001201 RID: 4609
		protected static readonly Type Int32Type = typeof(int);

		// Token: 0x04001202 RID: 4610
		protected static readonly Type Int64Type = typeof(long);

		// Token: 0x04001203 RID: 4611
		protected static readonly Type StringType = typeof(string);

		// Token: 0x04001204 RID: 4612
		protected static readonly Type XmlAtomicValueType = typeof(XmlAtomicValue);

		// Token: 0x04001205 RID: 4613
		protected static readonly Type ObjectType = typeof(object);

		// Token: 0x04001206 RID: 4614
		protected static readonly Type ByteType = typeof(byte);

		// Token: 0x04001207 RID: 4615
		protected static readonly Type Int16Type = typeof(short);

		// Token: 0x04001208 RID: 4616
		protected static readonly Type SByteType = typeof(sbyte);

		// Token: 0x04001209 RID: 4617
		protected static readonly Type UInt16Type = typeof(ushort);

		// Token: 0x0400120A RID: 4618
		protected static readonly Type UInt32Type = typeof(uint);

		// Token: 0x0400120B RID: 4619
		protected static readonly Type UInt64Type = typeof(ulong);

		// Token: 0x0400120C RID: 4620
		protected static readonly Type XPathItemType = typeof(XPathItem);

		// Token: 0x0400120D RID: 4621
		protected static readonly Type DoubleType = typeof(double);

		// Token: 0x0400120E RID: 4622
		protected static readonly Type SingleType = typeof(float);

		// Token: 0x0400120F RID: 4623
		protected static readonly Type DateTimeType = typeof(DateTime);

		// Token: 0x04001210 RID: 4624
		protected static readonly Type DateTimeOffsetType = typeof(DateTimeOffset);

		// Token: 0x04001211 RID: 4625
		protected static readonly Type BooleanType = typeof(bool);

		// Token: 0x04001212 RID: 4626
		protected static readonly Type ByteArrayType = typeof(byte[]);

		// Token: 0x04001213 RID: 4627
		protected static readonly Type XmlQualifiedNameType = typeof(XmlQualifiedName);

		// Token: 0x04001214 RID: 4628
		protected static readonly Type UriType = typeof(Uri);

		// Token: 0x04001215 RID: 4629
		protected static readonly Type TimeSpanType = typeof(TimeSpan);

		// Token: 0x04001216 RID: 4630
		protected static readonly Type XPathNavigatorType = typeof(XPathNavigator);
	}
}
