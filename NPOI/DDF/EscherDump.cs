using System;
using System.IO;
using System.Text;
using ICSharpCode.SharpZipLib.Zip.Compression;
using ICSharpCode.SharpZipLib.Zip.Compression.Streams;
using NPOI.Util;

namespace NPOI.DDF
{
	// Token: 0x0200012D RID: 301
	public class EscherDump
	{
		// Token: 0x06000832 RID: 2098 RVA: 0x0001DA38 File Offset: 0x0001BC38
		public void Dump(byte[] data, int offset, int size)
		{
			IEscherRecordFactory escherRecordFactory = new DefaultEscherRecordFactory();
			int num;
			for (int i = offset; i < offset + size; i += num)
			{
				EscherRecord escherRecord = escherRecordFactory.CreateRecord(data, i);
				num = escherRecord.FillFields(data, i, escherRecordFactory);
				Console.WriteLine(escherRecord.ToString());
			}
		}

		// Token: 0x06000833 RID: 2099 RVA: 0x0001DA78 File Offset: 0x0001BC78
		public void DumpOld(long maxLength, Stream in1)
		{
			long num = maxLength;
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = false;
			while (!flag && num > 0L)
			{
				stringBuilder = new StringBuilder();
				short num2 = LittleEndian.ReadShort(in1);
				short num3 = LittleEndian.ReadShort(in1);
				int i = LittleEndian.ReadInt(in1);
				num -= 8L;
				short num4 = num3;
				string value;
				switch (num4)
				{
				case -4096:
					value = "MsofbtDggContainer";
					break;
				case -4095:
					value = "MsofbtBstoreContainer";
					break;
				case -4094:
					value = "MsofbtDgContainer";
					break;
				case -4093:
					value = "MsofbtSpgrContainer";
					break;
				case -4092:
					value = "MsofbtSpContainer";
					break;
				case -4091:
					value = "MsofbtSolverContainer";
					break;
				case -4090:
					value = "MsofbtDgg";
					break;
				case -4089:
					value = "MsofbtBSE";
					break;
				case -4088:
					value = "MsofbtDg";
					break;
				case -4087:
					value = "MsofbtSpgr";
					break;
				case -4086:
					value = "MsofbtSp";
					break;
				case -4085:
					value = "MsofbtOPT";
					break;
				case -4084:
					value = "MsofbtTextbox";
					break;
				case -4083:
					value = "MsofbtClientTextbox";
					break;
				case -4082:
					value = "MsofbtAnchor";
					break;
				case -4081:
					value = "MsofbtChildAnchor";
					break;
				case -4080:
					value = "MsofbtClientAnchor";
					break;
				case -4079:
					value = "MsofbtClientData";
					break;
				case -4078:
					value = "MsofbtConnectorRule";
					break;
				case -4077:
					value = "MsofbtAlignRule";
					break;
				case -4076:
					value = "MsofbtArcRule";
					break;
				case -4075:
					value = "MsofbtClientRule";
					break;
				case -4074:
					value = "MsofbtCLSID";
					break;
				case -4073:
					value = "MsofbtCalloutRule";
					break;
				default:
					switch (num4)
					{
					case -3816:
						value = "MsofbtRegroupItem";
						goto IL_276;
					case -3815:
						value = "MsofbtSelection";
						goto IL_276;
					case -3814:
						value = "MsofbtColorMRU";
						goto IL_276;
					case -3811:
						value = "MsofbtDeletedPspl";
						goto IL_276;
					case -3810:
						value = "MsofbtSplitMenuColors";
						goto IL_276;
					case -3809:
						value = "MsofbtOleObject";
						goto IL_276;
					case -3808:
						value = "MsofbtColorScheme";
						goto IL_276;
					case -3806:
						value = "MsofbtUDefProp";
						goto IL_276;
					}
					if (num3 >= -4072 && num3 <= -3817)
					{
						value = "MsofbtBLIP";
					}
					else if ((num2 & 15) == 15)
					{
						value = "UNKNOWN container";
					}
					else
					{
						value = "UNKNOWN ID";
					}
					break;
				}
				IL_276:
				stringBuilder.Append("  ");
				stringBuilder.Append(HexDump.ToHex(num3));
				stringBuilder.Append("  ").Append(value).Append(" [");
				stringBuilder.Append(HexDump.ToHex(num2));
				stringBuilder.Append(',');
				stringBuilder.Append(HexDump.ToHex(i));
				stringBuilder.Append("]  instance: ");
				stringBuilder.Append(HexDump.ToHex((short)(num2 >> 4)));
				Console.WriteLine(stringBuilder.ToString());
				if (num3 == -4089 && 36L <= num && 36 <= i)
				{
					stringBuilder = new StringBuilder("    btWin32: ");
					byte b = (byte)in1.ReadByte();
					stringBuilder.Append(HexDump.ToHex(b));
					stringBuilder.Append(this.GetBlipType(b));
					stringBuilder.Append("  btMacOS: ");
					b = (byte)in1.ReadByte();
					stringBuilder.Append(HexDump.ToHex(b));
					stringBuilder.Append(this.GetBlipType(b));
					Console.WriteLine(stringBuilder.ToString());
					Console.WriteLine("    rgbUid:");
					HexDump.Dump(in1, 0, 16);
					Console.Write("    tag: ");
					this.OutHex(2, in1);
					Console.WriteLine();
					Console.Write("    size: ");
					this.OutHex(4, in1);
					Console.WriteLine();
					Console.Write("    cRef: ");
					this.OutHex(4, in1);
					Console.WriteLine();
					Console.Write("    offs: ");
					this.OutHex(4, in1);
					Console.WriteLine();
					Console.Write("    usage: ");
					this.OutHex(4, in1);
					Console.WriteLine();
					Console.Write("    cbName: ");
					this.OutHex(4, in1);
					Console.WriteLine();
					Console.Write("    unused2: ");
					this.OutHex(4, in1);
					Console.WriteLine();
					Console.Write("    unused3: ");
					this.OutHex(4, in1);
					Console.WriteLine();
					num -= 36L;
					i = 0;
				}
				else if (num3 == -4080 && 18L <= num && 18 <= i)
				{
					Console.Write("    Flag: ");
					this.OutHex(2, in1);
					Console.WriteLine();
					Console.Write("    Col1: ");
					this.OutHex(2, in1);
					Console.Write("    dX1: ");
					this.OutHex(2, in1);
					Console.Write("    Row1: ");
					this.OutHex(2, in1);
					Console.Write("    dY1: ");
					this.OutHex(2, in1);
					Console.WriteLine();
					Console.Write("    Col2: ");
					this.OutHex(2, in1);
					Console.Write("    dX2: ");
					this.OutHex(2, in1);
					Console.Write("    Row2: ");
					this.OutHex(2, in1);
					Console.Write("    dY2: ");
					this.OutHex(2, in1);
					Console.WriteLine();
					num -= 18L;
					i -= 18;
				}
				else if (num3 == -4085 || num3 == -3806)
				{
					int num5 = 0;
					Console.WriteLine("    PROPID        VALUE");
					while (i >= 6 + num5)
					{
						if (num < (long)(6 + num5))
						{
							break;
						}
						short num6 = LittleEndian.ReadShort(in1);
						int num7 = LittleEndian.ReadInt(in1);
						i -= 6;
						num -= 6L;
						Console.Write("    ");
						Console.Write(HexDump.ToHex(num6));
						Console.Write(" (");
						int num8 = (int)(num6 & 16383);
						Console.Write(" " + num8);
						if ((num6 & -32768) == 0)
						{
							if ((num6 & 16384) != 0)
							{
								Console.Write(", fBlipID");
							}
							Console.Write(")  ");
							Console.Write(HexDump.ToHex(num7));
							if ((num6 & 16384) == 0)
							{
								Console.Write(" (");
								Console.Write(this.Dec1616(num7));
								Console.Write(')');
								Console.Write(" {" + this.PropertyName((short)num8) + "}");
							}
							Console.WriteLine();
						}
						else
						{
							Console.Write(", fComplex)  ");
							Console.Write(HexDump.ToHex(num7));
							Console.Write(" - Complex prop len");
							Console.WriteLine(" {" + this.PropertyName((short)num8) + "}");
							num5 += num7;
						}
					}
					while (((long)num5 & num) > 0L)
					{
						short num9 = (num5 > (int)num) ? ((short)num) : ((short)num5);
						HexDump.Dump(in1, 0, (int)num9);
						num5 -= (int)num9;
						i -= (int)num9;
						num -= (long)num9;
					}
				}
				else if (num3 == -4078)
				{
					Console.Write("    Connector rule: ");
					Console.Write(LittleEndian.ReadInt(in1));
					Console.Write("    ShapeID A: ");
					Console.Write(LittleEndian.ReadInt(in1));
					Console.Write("   ShapeID B: ");
					Console.Write(LittleEndian.ReadInt(in1));
					Console.Write("    ShapeID connector: ");
					Console.Write(LittleEndian.ReadInt(in1));
					Console.Write("   Connect pt A: ");
					Console.Write(LittleEndian.ReadInt(in1));
					Console.Write("   Connect pt B: ");
					Console.WriteLine(LittleEndian.ReadInt(in1));
					i -= 24;
					num -= 24L;
				}
				else if (num3 >= -4072 && num3 < -3817)
				{
					Console.WriteLine("    Secondary UID: ");
					HexDump.Dump(in1, 0, 16);
					Console.WriteLine("    Cache of size: " + HexDump.ToHex(LittleEndian.ReadInt(in1)));
					Console.WriteLine("    Boundary top: " + HexDump.ToHex(LittleEndian.ReadInt(in1)));
					Console.WriteLine("    Boundary left: " + HexDump.ToHex(LittleEndian.ReadInt(in1)));
					Console.WriteLine("    Boundary width: " + HexDump.ToHex(LittleEndian.ReadInt(in1)));
					Console.WriteLine("    Boundary height: " + HexDump.ToHex(LittleEndian.ReadInt(in1)));
					Console.WriteLine("    X: " + HexDump.ToHex(LittleEndian.ReadInt(in1)));
					Console.WriteLine("    Y: " + HexDump.ToHex(LittleEndian.ReadInt(in1)));
					Console.WriteLine("    Cache of saved size: " + HexDump.ToHex(LittleEndian.ReadInt(in1)));
					Console.WriteLine("    Compression Flag: " + HexDump.ToHex((byte)in1.ReadByte()));
					Console.WriteLine("    Filter: " + HexDump.ToHex((byte)in1.ReadByte()));
					Console.WriteLine("    Data (after decompression): ");
					i -= 50;
					num -= 50L;
					short num9 = (i > (int)num) ? ((short)num) : ((short)i);
					byte[] array = new byte[(int)num9];
					int num10 = in1.Read(array, 0, array.Length);
					while (num10 != -1 && num10 < (int)num9)
					{
						num10 += in1.Read(array, num10, array.Length);
					}
					using (MemoryStream memoryStream = new MemoryStream(array))
					{
						Inflater inf = new Inflater(false);
						using (InflaterInputStream inflaterInputStream = new InflaterInputStream(memoryStream, inf))
						{
							int bytesToDump = -1;
							HexDump.Dump(inflaterInputStream, 0, bytesToDump);
							i -= (int)num9;
							num -= (long)num9;
						}
					}
				}
				bool flag2 = (num2 & 15) == 15;
				if (flag2 && num >= 0L)
				{
					if (i <= (int)num)
					{
						Console.WriteLine("            completed within");
					}
					else
					{
						Console.WriteLine("            continued elsewhere");
					}
				}
				else if (num >= 0L)
				{
					short num9 = (i > (int)num) ? ((short)num) : ((short)i);
					if (num9 != 0)
					{
						HexDump.Dump(in1, 0, (int)num9);
						num -= (long)num9;
					}
				}
				else
				{
					Console.WriteLine(" >> OVERRUN <<");
				}
			}
		}

		// Token: 0x06000834 RID: 2100 RVA: 0x0001E454 File Offset: 0x0001C654
		private string PropertyName(short propertyId)
		{
			EscherDump.PropName[] array = new EscherDump.PropName[]
			{
				new EscherDump.PropName(4, "transform.rotation"),
				new EscherDump.PropName(119, "protection.lockrotation"),
				new EscherDump.PropName(120, "protection.lockaspectratio"),
				new EscherDump.PropName(121, "protection.lockposition"),
				new EscherDump.PropName(122, "protection.lockagainstselect"),
				new EscherDump.PropName(123, "protection.lockcropping"),
				new EscherDump.PropName(124, "protection.lockvertices"),
				new EscherDump.PropName(125, "protection.locktext"),
				new EscherDump.PropName(126, "protection.lockadjusthandles"),
				new EscherDump.PropName(127, "protection.lockagainstgrouping"),
				new EscherDump.PropName(128, "text.textid"),
				new EscherDump.PropName(129, "text.textleft"),
				new EscherDump.PropName(130, "text.texttop"),
				new EscherDump.PropName(131, "text.textright"),
				new EscherDump.PropName(132, "text.textbottom"),
				new EscherDump.PropName(133, "text.wraptext"),
				new EscherDump.PropName(134, "text.scaletext"),
				new EscherDump.PropName(135, "text.anchortext"),
				new EscherDump.PropName(136, "text.textflow"),
				new EscherDump.PropName(137, "text.fontrotation"),
				new EscherDump.PropName(138, "text.idofnextshape"),
				new EscherDump.PropName(139, "text.bidir"),
				new EscherDump.PropName(187, "text.singleclickselects"),
				new EscherDump.PropName(188, "text.usehostmargins"),
				new EscherDump.PropName(189, "text.rotatetextwithshape"),
				new EscherDump.PropName(190, "text.sizeshapetofittext"),
				new EscherDump.PropName(191, "text.sizetexttofitshape"),
				new EscherDump.PropName(192, "geotext.unicode"),
				new EscherDump.PropName(193, "geotext.rtftext"),
				new EscherDump.PropName(194, "geotext.alignmentoncurve"),
				new EscherDump.PropName(195, "geotext.defaultpointsize"),
				new EscherDump.PropName(196, "geotext.textspacing"),
				new EscherDump.PropName(197, "geotext.fontfamilyname"),
				new EscherDump.PropName(240, "geotext.reverseroworder"),
				new EscherDump.PropName(241, "geotext.hastexteffect"),
				new EscherDump.PropName(242, "geotext.rotatecharacters"),
				new EscherDump.PropName(243, "geotext.kerncharacters"),
				new EscherDump.PropName(244, "geotext.tightortrack"),
				new EscherDump.PropName(245, "geotext.stretchtofitshape"),
				new EscherDump.PropName(246, "geotext.charboundingbox"),
				new EscherDump.PropName(247, "geotext.scaletextonpath"),
				new EscherDump.PropName(248, "geotext.stretchcharheight"),
				new EscherDump.PropName(249, "geotext.nomeasurealongpath"),
				new EscherDump.PropName(250, "geotext.boldfont"),
				new EscherDump.PropName(251, "geotext.italicfont"),
				new EscherDump.PropName(252, "geotext.underlinefont"),
				new EscherDump.PropName(253, "geotext.shadowfont"),
				new EscherDump.PropName(254, "geotext.smallcapsfont"),
				new EscherDump.PropName(255, "geotext.strikethroughfont"),
				new EscherDump.PropName(256, "blip.cropfromtop"),
				new EscherDump.PropName(257, "blip.cropfrombottom"),
				new EscherDump.PropName(258, "blip.cropfromleft"),
				new EscherDump.PropName(259, "blip.cropfromright"),
				new EscherDump.PropName(260, "blip.bliptodisplay"),
				new EscherDump.PropName(261, "blip.blipfilename"),
				new EscherDump.PropName(262, "blip.blipflags"),
				new EscherDump.PropName(263, "blip.transparentcolor"),
				new EscherDump.PropName(264, "blip.contrastSetting"),
				new EscherDump.PropName(265, "blip.brightnessSetting"),
				new EscherDump.PropName(266, "blip.gamma"),
				new EscherDump.PropName(267, "blip.pictureid"),
				new EscherDump.PropName(268, "blip.doublemod"),
				new EscherDump.PropName(269, "blip.picturefillmod"),
				new EscherDump.PropName(270, "blip.pictureline"),
				new EscherDump.PropName(271, "blip.printblip"),
				new EscherDump.PropName(272, "blip.printblipfilename"),
				new EscherDump.PropName(273, "blip.printflags"),
				new EscherDump.PropName(316, "blip.nohittestpicture"),
				new EscherDump.PropName(317, "blip.picturegray"),
				new EscherDump.PropName(318, "blip.picturebilevel"),
				new EscherDump.PropName(319, "blip.pictureactive"),
				new EscherDump.PropName(320, "geometry.left"),
				new EscherDump.PropName(321, "geometry.top"),
				new EscherDump.PropName(322, "geometry.right"),
				new EscherDump.PropName(323, "geometry.bottom"),
				new EscherDump.PropName(324, "geometry.shapepath"),
				new EscherDump.PropName(325, "geometry.vertices"),
				new EscherDump.PropName(326, "geometry.segmentinfo"),
				new EscherDump.PropName(327, "geometry.adjustvalue"),
				new EscherDump.PropName(328, "geometry.adjust2value"),
				new EscherDump.PropName(329, "geometry.adjust3value"),
				new EscherDump.PropName(330, "geometry.adjust4value"),
				new EscherDump.PropName(331, "geometry.adjust5value"),
				new EscherDump.PropName(332, "geometry.adjust6value"),
				new EscherDump.PropName(333, "geometry.adjust7value"),
				new EscherDump.PropName(334, "geometry.adjust8value"),
				new EscherDump.PropName(335, "geometry.adjust9value"),
				new EscherDump.PropName(336, "geometry.adjust10value"),
				new EscherDump.PropName(378, "geometry.shadowOK"),
				new EscherDump.PropName(379, "geometry.3dok"),
				new EscherDump.PropName(380, "geometry.lineok"),
				new EscherDump.PropName(381, "geometry.geotextok"),
				new EscherDump.PropName(382, "geometry.fillshadeshapeok"),
				new EscherDump.PropName(383, "geometry.fillok"),
				new EscherDump.PropName(384, "fill.filltype"),
				new EscherDump.PropName(385, "fill.fillcolor"),
				new EscherDump.PropName(386, "fill.fillopacity"),
				new EscherDump.PropName(387, "fill.fillbackcolor"),
				new EscherDump.PropName(388, "fill.backopacity"),
				new EscherDump.PropName(389, "fill.crmod"),
				new EscherDump.PropName(390, "fill.patterntexture"),
				new EscherDump.PropName(391, "fill.blipfilename"),
				new EscherDump.PropName(392, "fill.blipflags"),
				new EscherDump.PropName(393, "fill.width"),
				new EscherDump.PropName(394, "fill.height"),
				new EscherDump.PropName(395, "fill.angle"),
				new EscherDump.PropName(396, "fill.focus"),
				new EscherDump.PropName(397, "fill.toleft"),
				new EscherDump.PropName(398, "fill.totop"),
				new EscherDump.PropName(399, "fill.toright"),
				new EscherDump.PropName(400, "fill.tobottom"),
				new EscherDump.PropName(401, "fill.rectleft"),
				new EscherDump.PropName(402, "fill.recttop"),
				new EscherDump.PropName(403, "fill.rectright"),
				new EscherDump.PropName(404, "fill.rectbottom"),
				new EscherDump.PropName(405, "fill.dztype"),
				new EscherDump.PropName(406, "fill.shadepReset"),
				new EscherDump.PropName(407, "fill.shadecolors"),
				new EscherDump.PropName(408, "fill.originx"),
				new EscherDump.PropName(409, "fill.originy"),
				new EscherDump.PropName(410, "fill.shapeoriginx"),
				new EscherDump.PropName(411, "fill.shapeoriginy"),
				new EscherDump.PropName(412, "fill.shadetype"),
				new EscherDump.PropName(443, "fill.filled"),
				new EscherDump.PropName(444, "fill.hittestfill"),
				new EscherDump.PropName(445, "fill.shape"),
				new EscherDump.PropName(446, "fill.userect"),
				new EscherDump.PropName(447, "fill.nofillhittest"),
				new EscherDump.PropName(448, "linestyle.color"),
				new EscherDump.PropName(449, "linestyle.opacity"),
				new EscherDump.PropName(450, "linestyle.backcolor"),
				new EscherDump.PropName(451, "linestyle.crmod"),
				new EscherDump.PropName(452, "linestyle.linetype"),
				new EscherDump.PropName(453, "linestyle.fillblip"),
				new EscherDump.PropName(454, "linestyle.fillblipname"),
				new EscherDump.PropName(455, "linestyle.fillblipflags"),
				new EscherDump.PropName(456, "linestyle.fillwidth"),
				new EscherDump.PropName(457, "linestyle.fillheight"),
				new EscherDump.PropName(458, "linestyle.filldztype"),
				new EscherDump.PropName(459, "linestyle.linewidth"),
				new EscherDump.PropName(460, "linestyle.linemiterlimit"),
				new EscherDump.PropName(461, "linestyle.linestyle"),
				new EscherDump.PropName(462, "linestyle.linedashing"),
				new EscherDump.PropName(463, "linestyle.linedashstyle"),
				new EscherDump.PropName(464, "linestyle.linestartarrowhead"),
				new EscherDump.PropName(465, "linestyle.lineendarrowhead"),
				new EscherDump.PropName(466, "linestyle.linestartarrowwidth"),
				new EscherDump.PropName(467, "linestyle.lineestartarrowLength"),
				new EscherDump.PropName(468, "linestyle.lineendarrowwidth"),
				new EscherDump.PropName(469, "linestyle.lineendarrowLength"),
				new EscherDump.PropName(470, "linestyle.linejoinstyle"),
				new EscherDump.PropName(471, "linestyle.lineendcapstyle"),
				new EscherDump.PropName(507, "linestyle.arrowheadsok"),
				new EscherDump.PropName(508, "linestyle.anyline"),
				new EscherDump.PropName(509, "linestyle.hitlinetest"),
				new EscherDump.PropName(510, "linestyle.linefillshape"),
				new EscherDump.PropName(511, "linestyle.nolinedrawdash"),
				new EscherDump.PropName(512, "shadowstyle.type"),
				new EscherDump.PropName(513, "shadowstyle.color"),
				new EscherDump.PropName(514, "shadowstyle.highlight"),
				new EscherDump.PropName(515, "shadowstyle.crmod"),
				new EscherDump.PropName(516, "shadowstyle.opacity"),
				new EscherDump.PropName(517, "shadowstyle.offsetx"),
				new EscherDump.PropName(518, "shadowstyle.offsety"),
				new EscherDump.PropName(519, "shadowstyle.secondoffsetx"),
				new EscherDump.PropName(520, "shadowstyle.secondoffsety"),
				new EscherDump.PropName(521, "shadowstyle.scalextox"),
				new EscherDump.PropName(522, "shadowstyle.scaleytox"),
				new EscherDump.PropName(523, "shadowstyle.scalextoy"),
				new EscherDump.PropName(524, "shadowstyle.scaleytoy"),
				new EscherDump.PropName(525, "shadowstyle.perspectivex"),
				new EscherDump.PropName(526, "shadowstyle.perspectivey"),
				new EscherDump.PropName(527, "shadowstyle.weight"),
				new EscherDump.PropName(528, "shadowstyle.originx"),
				new EscherDump.PropName(529, "shadowstyle.originy"),
				new EscherDump.PropName(574, "shadowstyle.shadow"),
				new EscherDump.PropName(575, "shadowstyle.shadowobsured"),
				new EscherDump.PropName(576, "perspective.type"),
				new EscherDump.PropName(577, "perspective.offsetx"),
				new EscherDump.PropName(578, "perspective.offsety"),
				new EscherDump.PropName(579, "perspective.scalextox"),
				new EscherDump.PropName(580, "perspective.scaleytox"),
				new EscherDump.PropName(581, "perspective.scalextoy"),
				new EscherDump.PropName(582, "perspective.scaleytox"),
				new EscherDump.PropName(583, "perspective.perspectivex"),
				new EscherDump.PropName(584, "perspective.perspectivey"),
				new EscherDump.PropName(585, "perspective.weight"),
				new EscherDump.PropName(586, "perspective.originx"),
				new EscherDump.PropName(587, "perspective.originy"),
				new EscherDump.PropName(639, "perspective.perspectiveon"),
				new EscherDump.PropName(640, "3d.specularamount"),
				new EscherDump.PropName(661, "3d.diffuseamount"),
				new EscherDump.PropName(662, "3d.shininess"),
				new EscherDump.PropName(663, "3d.edGethickness"),
				new EscherDump.PropName(664, "3d.extrudeforward"),
				new EscherDump.PropName(665, "3d.extrudebackward"),
				new EscherDump.PropName(666, "3d.extrudeplane"),
				new EscherDump.PropName(667, "3d.extrusioncolor"),
				new EscherDump.PropName(648, "3d.crmod"),
				new EscherDump.PropName(700, "3d.3deffect"),
				new EscherDump.PropName(701, "3d.metallic"),
				new EscherDump.PropName(702, "3d.useextrusioncolor"),
				new EscherDump.PropName(703, "3d.lightface"),
				new EscherDump.PropName(704, "3dstyle.yrotationangle"),
				new EscherDump.PropName(705, "3dstyle.xrotationangle"),
				new EscherDump.PropName(706, "3dstyle.rotationaxisx"),
				new EscherDump.PropName(707, "3dstyle.rotationaxisy"),
				new EscherDump.PropName(708, "3dstyle.rotationaxisz"),
				new EscherDump.PropName(709, "3dstyle.rotationangle"),
				new EscherDump.PropName(710, "3dstyle.rotationcenterx"),
				new EscherDump.PropName(711, "3dstyle.rotationcentery"),
				new EscherDump.PropName(712, "3dstyle.rotationcenterz"),
				new EscherDump.PropName(713, "3dstyle.rendermode"),
				new EscherDump.PropName(714, "3dstyle.tolerance"),
				new EscherDump.PropName(715, "3dstyle.xviewpoint"),
				new EscherDump.PropName(716, "3dstyle.yviewpoint"),
				new EscherDump.PropName(717, "3dstyle.zviewpoint"),
				new EscherDump.PropName(718, "3dstyle.originx"),
				new EscherDump.PropName(719, "3dstyle.originy"),
				new EscherDump.PropName(720, "3dstyle.skewangle"),
				new EscherDump.PropName(721, "3dstyle.skewamount"),
				new EscherDump.PropName(722, "3dstyle.ambientintensity"),
				new EscherDump.PropName(723, "3dstyle.keyx"),
				new EscherDump.PropName(724, "3dstyle.keyy"),
				new EscherDump.PropName(725, "3dstyle.keyz"),
				new EscherDump.PropName(726, "3dstyle.keyintensity"),
				new EscherDump.PropName(727, "3dstyle.fillx"),
				new EscherDump.PropName(728, "3dstyle.filly"),
				new EscherDump.PropName(729, "3dstyle.fillz"),
				new EscherDump.PropName(730, "3dstyle.fillintensity"),
				new EscherDump.PropName(763, "3dstyle.constrainrotation"),
				new EscherDump.PropName(764, "3dstyle.rotationcenterauto"),
				new EscherDump.PropName(765, "3dstyle.parallel"),
				new EscherDump.PropName(766, "3dstyle.keyharsh"),
				new EscherDump.PropName(767, "3dstyle.fillharsh"),
				new EscherDump.PropName(769, "shape.master"),
				new EscherDump.PropName(771, "shape.connectorstyle"),
				new EscherDump.PropName(772, "shape.blackandwhiteSettings"),
				new EscherDump.PropName(773, "shape.wmodepurebw"),
				new EscherDump.PropName(774, "shape.wmodebw"),
				new EscherDump.PropName(826, "shape.oleicon"),
				new EscherDump.PropName(827, "shape.preferrelativeresize"),
				new EscherDump.PropName(828, "shape.lockshapetype"),
				new EscherDump.PropName(830, "shape.deleteattachedobject"),
				new EscherDump.PropName(831, "shape.backgroundshape"),
				new EscherDump.PropName(832, "callout.callouttype"),
				new EscherDump.PropName(833, "callout.xycalloutgap"),
				new EscherDump.PropName(834, "callout.calloutangle"),
				new EscherDump.PropName(835, "callout.calloutdroptype"),
				new EscherDump.PropName(836, "callout.calloutdropspecified"),
				new EscherDump.PropName(837, "callout.calloutLengthspecified"),
				new EscherDump.PropName(889, "callout.iscallout"),
				new EscherDump.PropName(890, "callout.calloutaccentbar"),
				new EscherDump.PropName(891, "callout.callouttextborder"),
				new EscherDump.PropName(892, "callout.calloutminusx"),
				new EscherDump.PropName(893, "callout.calloutminusy"),
				new EscherDump.PropName(894, "callout.dropauto"),
				new EscherDump.PropName(895, "callout.Lengthspecified"),
				new EscherDump.PropName(896, "groupshape.shapename"),
				new EscherDump.PropName(897, "groupshape.description"),
				new EscherDump.PropName(898, "groupshape.hyperlink"),
				new EscherDump.PropName(899, "groupshape.wrappolygonvertices"),
				new EscherDump.PropName(900, "groupshape.wrapdistleft"),
				new EscherDump.PropName(901, "groupshape.wrapdisttop"),
				new EscherDump.PropName(902, "groupshape.wrapdistright"),
				new EscherDump.PropName(903, "groupshape.wrapdistbottom"),
				new EscherDump.PropName(904, "groupshape.regroupid"),
				new EscherDump.PropName(953, "groupshape.editedwrap"),
				new EscherDump.PropName(954, "groupshape.behinddocument"),
				new EscherDump.PropName(955, "groupshape.ondblclicknotify"),
				new EscherDump.PropName(956, "groupshape.isbutton"),
				new EscherDump.PropName(957, "groupshape.1dadjustment"),
				new EscherDump.PropName(958, "groupshape.hidden"),
				new EscherDump.PropName(959, "groupshape.print")
			};
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].id == (int)propertyId)
				{
					return array[i].name;
				}
			}
			return "unknown property";
		}

		// Token: 0x06000835 RID: 2101 RVA: 0x0001FA7C File Offset: 0x0001DC7C
		private string GetBlipType(byte b)
		{
			switch (b)
			{
			case 0:
				return " ERROR";
			case 1:
				return " UNKNOWN";
			case 2:
				return " EMF";
			case 3:
				return " WMF";
			case 4:
				return " PICT";
			case 5:
				return " JPEG";
			case 6:
				return " PNG";
			case 7:
				return " DIB";
			default:
				if (b < 32)
				{
					return " NotKnown";
				}
				return " Client";
			}
		}

		// Token: 0x06000836 RID: 2102 RVA: 0x0001FAF4 File Offset: 0x0001DCF4
		private string Dec1616(int n32)
		{
			string arg = "";
			arg += (short)(n32 >> 16);
			arg += '.';
			return arg + (short)(n32 & -1);
		}

		// Token: 0x06000837 RID: 2103 RVA: 0x0001FB38 File Offset: 0x0001DD38
		private void OutHex(int bytes, Stream in1)
		{
			switch (bytes)
			{
			case 1:
				Console.Write(HexDump.ToHex((byte)in1.ReadByte()));
				return;
			case 2:
				Console.Write(HexDump.ToHex(LittleEndian.ReadShort(in1)));
				return;
			case 4:
				Console.Write(HexDump.ToHex(LittleEndian.ReadInt(in1)));
				return;
			}
			throw new IOException("Unable to output variable of that width");
		}

		// Token: 0x06000838 RID: 2104 RVA: 0x0001FB9F File Offset: 0x0001DD9F
		public void Dump(int recordSize, byte[] data)
		{
			this.Dump(data, 0, recordSize);
		}

		// Token: 0x0200012E RID: 302
		private class PropName
		{
			// Token: 0x06000839 RID: 2105 RVA: 0x0001FBAA File Offset: 0x0001DDAA
			public PropName(int id, string name)
			{
				this.id = id;
				this.name = name;
			}

			// Token: 0x0400051E RID: 1310
			public int id;

			// Token: 0x0400051F RID: 1311
			public string name;
		}
	}
}
