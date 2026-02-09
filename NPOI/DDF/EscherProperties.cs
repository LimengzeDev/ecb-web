using System;
using System.Collections;

namespace NPOI.DDF
{
	// Token: 0x02000132 RID: 306
	public class EscherProperties
	{
		// Token: 0x06000870 RID: 2160 RVA: 0x00021100 File Offset: 0x0001F300
		private static void InitProps()
		{
			if (EscherProperties.properties == null)
			{
				EscherProperties.properties = new Hashtable();
				EscherProperties.AddProp(4, EscherProperties.GetData("transform.rotation"));
				EscherProperties.AddProp(119, EscherProperties.GetData("protection.lockrotation"));
				EscherProperties.AddProp(120, EscherProperties.GetData("protection.lockaspectratio"));
				EscherProperties.AddProp(121, EscherProperties.GetData("protection.lockposition"));
				EscherProperties.AddProp(122, EscherProperties.GetData("protection.lockagainstselect"));
				EscherProperties.AddProp(123, EscherProperties.GetData("protection.lockcropping"));
				EscherProperties.AddProp(124, EscherProperties.GetData("protection.lockvertices"));
				EscherProperties.AddProp(125, EscherProperties.GetData("protection.locktext"));
				EscherProperties.AddProp(126, EscherProperties.GetData("protection.lockadjusthandles"));
				EscherProperties.AddProp(127, EscherProperties.GetData("protection.lockagainstgrouping", 1));
				EscherProperties.AddProp(128, EscherProperties.GetData("text.textid"));
				EscherProperties.AddProp(129, EscherProperties.GetData("text.textleft"));
				EscherProperties.AddProp(130, EscherProperties.GetData("text.texttop"));
				EscherProperties.AddProp(131, EscherProperties.GetData("text.textright"));
				EscherProperties.AddProp(132, EscherProperties.GetData("text.textbottom"));
				EscherProperties.AddProp(133, EscherProperties.GetData("text.wraptext"));
				EscherProperties.AddProp(134, EscherProperties.GetData("text.scaletext"));
				EscherProperties.AddProp(135, EscherProperties.GetData("text.anchortext"));
				EscherProperties.AddProp(136, EscherProperties.GetData("text.textflow"));
				EscherProperties.AddProp(137, EscherProperties.GetData("text.fontrotation"));
				EscherProperties.AddProp(138, EscherProperties.GetData("text.idofnextshape"));
				EscherProperties.AddProp(139, EscherProperties.GetData("text.bidir"));
				EscherProperties.AddProp(187, EscherProperties.GetData("text.singleclickselects"));
				EscherProperties.AddProp(188, EscherProperties.GetData("text.usehostmargins"));
				EscherProperties.AddProp(189, EscherProperties.GetData("text.rotatetextwithshape"));
				EscherProperties.AddProp(190, EscherProperties.GetData("text.sizeshapetofittext"));
				EscherProperties.AddProp(191, EscherProperties.GetData("text.sizetexttofitshape", 1));
				EscherProperties.AddProp(192, EscherProperties.GetData("geotext.unicode"));
				EscherProperties.AddProp(193, EscherProperties.GetData("geotext.rtftext"));
				EscherProperties.AddProp(194, EscherProperties.GetData("geotext.alignmentoncurve"));
				EscherProperties.AddProp(195, EscherProperties.GetData("geotext.defaultpointsize"));
				EscherProperties.AddProp(196, EscherProperties.GetData("geotext.textspacing"));
				EscherProperties.AddProp(197, EscherProperties.GetData("geotext.fontfamilyname"));
				EscherProperties.AddProp(240, EscherProperties.GetData("geotext.reverseroworder"));
				EscherProperties.AddProp(241, EscherProperties.GetData("geotext.hastexteffect"));
				EscherProperties.AddProp(242, EscherProperties.GetData("geotext.rotatecharacters"));
				EscherProperties.AddProp(243, EscherProperties.GetData("geotext.kerncharacters"));
				EscherProperties.AddProp(244, EscherProperties.GetData("geotext.tightortrack"));
				EscherProperties.AddProp(245, EscherProperties.GetData("geotext.stretchtofitshape"));
				EscherProperties.AddProp(246, EscherProperties.GetData("geotext.charboundingbox"));
				EscherProperties.AddProp(247, EscherProperties.GetData("geotext.scaletextonpath"));
				EscherProperties.AddProp(248, EscherProperties.GetData("geotext.stretchcharheight"));
				EscherProperties.AddProp(249, EscherProperties.GetData("geotext.nomeasurealongpath"));
				EscherProperties.AddProp(250, EscherProperties.GetData("geotext.boldfont"));
				EscherProperties.AddProp(251, EscherProperties.GetData("geotext.italicfont"));
				EscherProperties.AddProp(252, EscherProperties.GetData("geotext.underlinefont"));
				EscherProperties.AddProp(253, EscherProperties.GetData("geotext.shadowfont"));
				EscherProperties.AddProp(254, EscherProperties.GetData("geotext.smallcapsfont"));
				EscherProperties.AddProp(255, EscherProperties.GetData("geotext.strikethroughfont"));
				EscherProperties.AddProp(256, EscherProperties.GetData("blip.cropfromtop"));
				EscherProperties.AddProp(257, EscherProperties.GetData("blip.cropfrombottom"));
				EscherProperties.AddProp(258, EscherProperties.GetData("blip.cropfromleft"));
				EscherProperties.AddProp(259, EscherProperties.GetData("blip.cropfromright"));
				EscherProperties.AddProp(260, EscherProperties.GetData("blip.bliptodisplay"));
				EscherProperties.AddProp(261, EscherProperties.GetData("blip.blipfilename"));
				EscherProperties.AddProp(262, EscherProperties.GetData("blip.blipflags"));
				EscherProperties.AddProp(263, EscherProperties.GetData("blip.transparentcolor"));
				EscherProperties.AddProp(264, EscherProperties.GetData("blip.contrastSetting"));
				EscherProperties.AddProp(265, EscherProperties.GetData("blip.brightnessSetting"));
				EscherProperties.AddProp(266, EscherProperties.GetData("blip.gamma"));
				EscherProperties.AddProp(267, EscherProperties.GetData("blip.pictureid"));
				EscherProperties.AddProp(268, EscherProperties.GetData("blip.doublemod"));
				EscherProperties.AddProp(269, EscherProperties.GetData("blip.pictureFillmod"));
				EscherProperties.AddProp(270, EscherProperties.GetData("blip.pictureline"));
				EscherProperties.AddProp(271, EscherProperties.GetData("blip.printblip"));
				EscherProperties.AddProp(272, EscherProperties.GetData("blip.printblipfilename"));
				EscherProperties.AddProp(273, EscherProperties.GetData("blip.printflags"));
				EscherProperties.AddProp(316, EscherProperties.GetData("blip.nohittestpicture"));
				EscherProperties.AddProp(317, EscherProperties.GetData("blip.picturegray"));
				EscherProperties.AddProp(318, EscherProperties.GetData("blip.picturebilevel"));
				EscherProperties.AddProp(319, EscherProperties.GetData("blip.pictureactive"));
				EscherProperties.AddProp(320, EscherProperties.GetData("geometry.left"));
				EscherProperties.AddProp(321, EscherProperties.GetData("geometry.top"));
				EscherProperties.AddProp(322, EscherProperties.GetData("geometry.right"));
				EscherProperties.AddProp(323, EscherProperties.GetData("geometry.bottom"));
				EscherProperties.AddProp(324, EscherProperties.GetData("geometry.shapepath", 3));
				EscherProperties.AddProp(325, EscherProperties.GetData("geometry.vertices", 5));
				EscherProperties.AddProp(326, EscherProperties.GetData("geometry.segmentinfo", 5));
				EscherProperties.AddProp(327, EscherProperties.GetData("geometry.adjustvalue"));
				EscherProperties.AddProp(328, EscherProperties.GetData("geometry.adjust2value"));
				EscherProperties.AddProp(329, EscherProperties.GetData("geometry.adjust3value"));
				EscherProperties.AddProp(330, EscherProperties.GetData("geometry.adjust4value"));
				EscherProperties.AddProp(331, EscherProperties.GetData("geometry.adjust5value"));
				EscherProperties.AddProp(332, EscherProperties.GetData("geometry.adjust6value"));
				EscherProperties.AddProp(333, EscherProperties.GetData("geometry.adjust7value"));
				EscherProperties.AddProp(334, EscherProperties.GetData("geometry.adjust8value"));
				EscherProperties.AddProp(335, EscherProperties.GetData("geometry.adjust9value"));
				EscherProperties.AddProp(336, EscherProperties.GetData("geometry.adjust10value"));
				EscherProperties.AddProp(378, EscherProperties.GetData("geometry.shadowOK"));
				EscherProperties.AddProp(379, EscherProperties.GetData("geometry.3dok"));
				EscherProperties.AddProp(380, EscherProperties.GetData("geometry.lineok"));
				EscherProperties.AddProp(381, EscherProperties.GetData("geometry.geotextok"));
				EscherProperties.AddProp(382, EscherProperties.GetData("geometry.fillshadeshapeok"));
				EscherProperties.AddProp(383, EscherProperties.GetData("geometry.fillok", 1));
				EscherProperties.AddProp(384, EscherProperties.GetData("fill.filltype"));
				EscherProperties.AddProp(385, EscherProperties.GetData("fill.fillcolor", 2));
				EscherProperties.AddProp(386, EscherProperties.GetData("fill.fillopacity"));
				EscherProperties.AddProp(387, EscherProperties.GetData("fill.fillbackcolor", 2));
				EscherProperties.AddProp(388, EscherProperties.GetData("fill.backopacity"));
				EscherProperties.AddProp(389, EscherProperties.GetData("fill.crmod"));
				EscherProperties.AddProp(390, EscherProperties.GetData("fill.patterntexture"));
				EscherProperties.AddProp(391, EscherProperties.GetData("fill.blipfilename"));
				EscherProperties.AddProp(392, EscherProperties.GetData("fill.blipflags"));
				EscherProperties.AddProp(393, EscherProperties.GetData("fill.width"));
				EscherProperties.AddProp(394, EscherProperties.GetData("fill.height"));
				EscherProperties.AddProp(395, EscherProperties.GetData("fill.angle"));
				EscherProperties.AddProp(396, EscherProperties.GetData("fill.focus"));
				EscherProperties.AddProp(397, EscherProperties.GetData("fill.toleft"));
				EscherProperties.AddProp(398, EscherProperties.GetData("fill.totop"));
				EscherProperties.AddProp(399, EscherProperties.GetData("fill.toright"));
				EscherProperties.AddProp(400, EscherProperties.GetData("fill.tobottom"));
				EscherProperties.AddProp(401, EscherProperties.GetData("fill.rectleft"));
				EscherProperties.AddProp(402, EscherProperties.GetData("fill.recttop"));
				EscherProperties.AddProp(403, EscherProperties.GetData("fill.rectright"));
				EscherProperties.AddProp(404, EscherProperties.GetData("fill.rectbottom"));
				EscherProperties.AddProp(405, EscherProperties.GetData("fill.dztype"));
				EscherProperties.AddProp(406, EscherProperties.GetData("fill.shadepReset"));
				EscherProperties.AddProp(407, EscherProperties.GetData("fill.shadecolors", 5));
				EscherProperties.AddProp(408, EscherProperties.GetData("fill.originx"));
				EscherProperties.AddProp(409, EscherProperties.GetData("fill.originy"));
				EscherProperties.AddProp(410, EscherProperties.GetData("fill.shapeoriginx"));
				EscherProperties.AddProp(411, EscherProperties.GetData("fill.shapeoriginy"));
				EscherProperties.AddProp(412, EscherProperties.GetData("fill.shadetype"));
				EscherProperties.AddProp(443, EscherProperties.GetData("fill.filled"));
				EscherProperties.AddProp(444, EscherProperties.GetData("fill.hittestfill"));
				EscherProperties.AddProp(445, EscherProperties.GetData("fill.shape"));
				EscherProperties.AddProp(446, EscherProperties.GetData("fill.userect"));
				EscherProperties.AddProp(447, EscherProperties.GetData("fill.nofillhittest", 1));
				EscherProperties.AddProp(448, EscherProperties.GetData("linestyle.color", 2));
				EscherProperties.AddProp(449, EscherProperties.GetData("linestyle.opacity"));
				EscherProperties.AddProp(450, EscherProperties.GetData("linestyle.backcolor", 2));
				EscherProperties.AddProp(451, EscherProperties.GetData("linestyle.crmod"));
				EscherProperties.AddProp(452, EscherProperties.GetData("linestyle.linetype"));
				EscherProperties.AddProp(453, EscherProperties.GetData("linestyle.fillblip"));
				EscherProperties.AddProp(454, EscherProperties.GetData("linestyle.fillblipname"));
				EscherProperties.AddProp(455, EscherProperties.GetData("linestyle.fillblipflags"));
				EscherProperties.AddProp(456, EscherProperties.GetData("linestyle.fillwidth"));
				EscherProperties.AddProp(457, EscherProperties.GetData("linestyle.fillheight"));
				EscherProperties.AddProp(458, EscherProperties.GetData("linestyle.filldztype"));
				EscherProperties.AddProp(459, EscherProperties.GetData("linestyle.linewidth"));
				EscherProperties.AddProp(460, EscherProperties.GetData("linestyle.linemiterlimit"));
				EscherProperties.AddProp(461, EscherProperties.GetData("linestyle.linestyle"));
				EscherProperties.AddProp(462, EscherProperties.GetData("linestyle.linedashing"));
				EscherProperties.AddProp(463, EscherProperties.GetData("linestyle.linedashstyle", 5));
				EscherProperties.AddProp(464, EscherProperties.GetData("linestyle.linestartarrowhead"));
				EscherProperties.AddProp(465, EscherProperties.GetData("linestyle.lineendarrowhead"));
				EscherProperties.AddProp(466, EscherProperties.GetData("linestyle.linestartarrowwidth"));
				EscherProperties.AddProp(467, EscherProperties.GetData("linestyle.lineestartarrowlength"));
				EscherProperties.AddProp(468, EscherProperties.GetData("linestyle.lineendarrowwidth"));
				EscherProperties.AddProp(469, EscherProperties.GetData("linestyle.lineendarrowlength"));
				EscherProperties.AddProp(470, EscherProperties.GetData("linestyle.linejoinstyle"));
				EscherProperties.AddProp(471, EscherProperties.GetData("linestyle.lineendcapstyle"));
				EscherProperties.AddProp(507, EscherProperties.GetData("linestyle.arrowheadsok"));
				EscherProperties.AddProp(508, EscherProperties.GetData("linestyle.anyline"));
				EscherProperties.AddProp(509, EscherProperties.GetData("linestyle.hitlinetest"));
				EscherProperties.AddProp(510, EscherProperties.GetData("linestyle.linefillshape"));
				EscherProperties.AddProp(511, EscherProperties.GetData("linestyle.nolinedrawdash", 1));
				EscherProperties.AddProp(512, EscherProperties.GetData("shadowstyle.type"));
				EscherProperties.AddProp(513, EscherProperties.GetData("shadowstyle.color", 2));
				EscherProperties.AddProp(514, EscherProperties.GetData("shadowstyle.highlight"));
				EscherProperties.AddProp(515, EscherProperties.GetData("shadowstyle.crmod"));
				EscherProperties.AddProp(516, EscherProperties.GetData("shadowstyle.opacity"));
				EscherProperties.AddProp(517, EscherProperties.GetData("shadowstyle.offsetx"));
				EscherProperties.AddProp(518, EscherProperties.GetData("shadowstyle.offsety"));
				EscherProperties.AddProp(519, EscherProperties.GetData("shadowstyle.secondoffsetx"));
				EscherProperties.AddProp(520, EscherProperties.GetData("shadowstyle.secondoffsety"));
				EscherProperties.AddProp(521, EscherProperties.GetData("shadowstyle.scalextox"));
				EscherProperties.AddProp(522, EscherProperties.GetData("shadowstyle.scaleytox"));
				EscherProperties.AddProp(523, EscherProperties.GetData("shadowstyle.scalextoy"));
				EscherProperties.AddProp(524, EscherProperties.GetData("shadowstyle.scaleytoy"));
				EscherProperties.AddProp(525, EscherProperties.GetData("shadowstyle.perspectivex"));
				EscherProperties.AddProp(526, EscherProperties.GetData("shadowstyle.perspectivey"));
				EscherProperties.AddProp(527, EscherProperties.GetData("shadowstyle.weight"));
				EscherProperties.AddProp(528, EscherProperties.GetData("shadowstyle.originx"));
				EscherProperties.AddProp(529, EscherProperties.GetData("shadowstyle.originy"));
				EscherProperties.AddProp(574, EscherProperties.GetData("shadowstyle.shadow"));
				EscherProperties.AddProp(575, EscherProperties.GetData("shadowstyle.shadowobsured"));
				EscherProperties.AddProp(576, EscherProperties.GetData("perspective.type"));
				EscherProperties.AddProp(577, EscherProperties.GetData("perspective.offsetx"));
				EscherProperties.AddProp(578, EscherProperties.GetData("perspective.offsety"));
				EscherProperties.AddProp(579, EscherProperties.GetData("perspective.scalextox"));
				EscherProperties.AddProp(580, EscherProperties.GetData("perspective.scaleytox"));
				EscherProperties.AddProp(581, EscherProperties.GetData("perspective.scalextoy"));
				EscherProperties.AddProp(582, EscherProperties.GetData("perspective.scaleytoy"));
				EscherProperties.AddProp(583, EscherProperties.GetData("perspective.perspectivex"));
				EscherProperties.AddProp(584, EscherProperties.GetData("perspective.perspectivey"));
				EscherProperties.AddProp(585, EscherProperties.GetData("perspective.weight"));
				EscherProperties.AddProp(586, EscherProperties.GetData("perspective.originx"));
				EscherProperties.AddProp(587, EscherProperties.GetData("perspective.originy"));
				EscherProperties.AddProp(639, EscherProperties.GetData("perspective.perspectiveon"));
				EscherProperties.AddProp(640, EscherProperties.GetData("3d.specularamount"));
				EscherProperties.AddProp(661, EscherProperties.GetData("3d.diffuseamount"));
				EscherProperties.AddProp(662, EscherProperties.GetData("3d.shininess"));
				EscherProperties.AddProp(663, EscherProperties.GetData("3d.edGethickness"));
				EscherProperties.AddProp(664, EscherProperties.GetData("3d.extrudeforward"));
				EscherProperties.AddProp(665, EscherProperties.GetData("3d.extrudebackward"));
				EscherProperties.AddProp(666, EscherProperties.GetData("3d.extrudeplane"));
				EscherProperties.AddProp(667, EscherProperties.GetData("3d.extrusioncolor", 2));
				EscherProperties.AddProp(648, EscherProperties.GetData("3d.crmod"));
				EscherProperties.AddProp(700, EscherProperties.GetData("3d.3deffect"));
				EscherProperties.AddProp(701, EscherProperties.GetData("3d.metallic"));
				EscherProperties.AddProp(702, EscherProperties.GetData("3d.useextrusioncolor", 2));
				EscherProperties.AddProp(703, EscherProperties.GetData("3d.lightface"));
				EscherProperties.AddProp(704, EscherProperties.GetData("3dstyle.yrotationangle"));
				EscherProperties.AddProp(705, EscherProperties.GetData("3dstyle.xrotationangle"));
				EscherProperties.AddProp(706, EscherProperties.GetData("3dstyle.rotationaxisx"));
				EscherProperties.AddProp(707, EscherProperties.GetData("3dstyle.rotationaxisy"));
				EscherProperties.AddProp(708, EscherProperties.GetData("3dstyle.rotationaxisz"));
				EscherProperties.AddProp(709, EscherProperties.GetData("3dstyle.rotationangle"));
				EscherProperties.AddProp(710, EscherProperties.GetData("3dstyle.rotationcenterx"));
				EscherProperties.AddProp(711, EscherProperties.GetData("3dstyle.rotationcentery"));
				EscherProperties.AddProp(712, EscherProperties.GetData("3dstyle.rotationcenterz"));
				EscherProperties.AddProp(713, EscherProperties.GetData("3dstyle.rendermode"));
				EscherProperties.AddProp(714, EscherProperties.GetData("3dstyle.tolerance"));
				EscherProperties.AddProp(715, EscherProperties.GetData("3dstyle.xviewpoint"));
				EscherProperties.AddProp(716, EscherProperties.GetData("3dstyle.yviewpoint"));
				EscherProperties.AddProp(717, EscherProperties.GetData("3dstyle.zviewpoint"));
				EscherProperties.AddProp(718, EscherProperties.GetData("3dstyle.originx"));
				EscherProperties.AddProp(719, EscherProperties.GetData("3dstyle.originy"));
				EscherProperties.AddProp(720, EscherProperties.GetData("3dstyle.skewangle"));
				EscherProperties.AddProp(721, EscherProperties.GetData("3dstyle.skewamount"));
				EscherProperties.AddProp(722, EscherProperties.GetData("3dstyle.ambientintensity"));
				EscherProperties.AddProp(723, EscherProperties.GetData("3dstyle.keyx"));
				EscherProperties.AddProp(724, EscherProperties.GetData("3dstyle.keyy"));
				EscherProperties.AddProp(725, EscherProperties.GetData("3dstyle.keyz"));
				EscherProperties.AddProp(726, EscherProperties.GetData("3dstyle.keyintensity"));
				EscherProperties.AddProp(727, EscherProperties.GetData("3dstyle.fillx"));
				EscherProperties.AddProp(728, EscherProperties.GetData("3dstyle.filly"));
				EscherProperties.AddProp(729, EscherProperties.GetData("3dstyle.fillz"));
				EscherProperties.AddProp(730, EscherProperties.GetData("3dstyle.fillintensity"));
				EscherProperties.AddProp(763, EscherProperties.GetData("3dstyle.constrainrotation"));
				EscherProperties.AddProp(764, EscherProperties.GetData("3dstyle.rotationcenterauto"));
				EscherProperties.AddProp(765, EscherProperties.GetData("3dstyle.parallel"));
				EscherProperties.AddProp(766, EscherProperties.GetData("3dstyle.keyharsh"));
				EscherProperties.AddProp(767, EscherProperties.GetData("3dstyle.fillharsh"));
				EscherProperties.AddProp(769, EscherProperties.GetData("shape.master"));
				EscherProperties.AddProp(771, EscherProperties.GetData("shape.connectorstyle"));
				EscherProperties.AddProp(772, EscherProperties.GetData("shape.blackandwhiteSettings"));
				EscherProperties.AddProp(773, EscherProperties.GetData("shape.wmodepurebw"));
				EscherProperties.AddProp(774, EscherProperties.GetData("shape.wmodebw"));
				EscherProperties.AddProp(826, EscherProperties.GetData("shape.oleicon"));
				EscherProperties.AddProp(827, EscherProperties.GetData("shape.preferrelativeresize"));
				EscherProperties.AddProp(828, EscherProperties.GetData("shape.lockshapetype"));
				EscherProperties.AddProp(830, EscherProperties.GetData("shape.deleteattachedobject"));
				EscherProperties.AddProp(831, EscherProperties.GetData("shape.backgroundshape"));
				EscherProperties.AddProp(832, EscherProperties.GetData("callout.callouttype"));
				EscherProperties.AddProp(833, EscherProperties.GetData("callout.xycalloutgap"));
				EscherProperties.AddProp(834, EscherProperties.GetData("callout.calloutangle"));
				EscherProperties.AddProp(835, EscherProperties.GetData("callout.calloutdroptype"));
				EscherProperties.AddProp(836, EscherProperties.GetData("callout.calloutdropspecified"));
				EscherProperties.AddProp(837, EscherProperties.GetData("callout.calloutlengthspecified"));
				EscherProperties.AddProp(889, EscherProperties.GetData("callout.iscallout"));
				EscherProperties.AddProp(890, EscherProperties.GetData("callout.calloutaccentbar"));
				EscherProperties.AddProp(891, EscherProperties.GetData("callout.callouttextborder"));
				EscherProperties.AddProp(892, EscherProperties.GetData("callout.calloutminusx"));
				EscherProperties.AddProp(893, EscherProperties.GetData("callout.calloutminusy"));
				EscherProperties.AddProp(894, EscherProperties.GetData("callout.dropauto"));
				EscherProperties.AddProp(895, EscherProperties.GetData("callout.lengthspecified"));
				EscherProperties.AddProp(896, EscherProperties.GetData("groupshape.shapename"));
				EscherProperties.AddProp(897, EscherProperties.GetData("groupshape.description"));
				EscherProperties.AddProp(898, EscherProperties.GetData("groupshape.hyperlink"));
				EscherProperties.AddProp(899, EscherProperties.GetData("groupshape.wrappolygonvertices", 5));
				EscherProperties.AddProp(900, EscherProperties.GetData("groupshape.wrapdistleft"));
				EscherProperties.AddProp(901, EscherProperties.GetData("groupshape.wrapdisttop"));
				EscherProperties.AddProp(902, EscherProperties.GetData("groupshape.wrapdistright"));
				EscherProperties.AddProp(903, EscherProperties.GetData("groupshape.wrapdistbottom"));
				EscherProperties.AddProp(904, EscherProperties.GetData("groupshape.regroupid"));
				EscherProperties.AddProp(953, EscherProperties.GetData("groupshape.editedwrap"));
				EscherProperties.AddProp(954, EscherProperties.GetData("groupshape.behinddocument"));
				EscherProperties.AddProp(955, EscherProperties.GetData("groupshape.ondblclicknotify"));
				EscherProperties.AddProp(956, EscherProperties.GetData("groupshape.isbutton"));
				EscherProperties.AddProp(957, EscherProperties.GetData("groupshape.1dadjustment"));
				EscherProperties.AddProp(958, EscherProperties.GetData("groupshape.hidden"));
				EscherProperties.AddProp(959, EscherProperties.GetData("groupshape.print", 1));
			}
		}

		// Token: 0x06000871 RID: 2161 RVA: 0x0002267D File Offset: 0x0002087D
		private static void AddProp(int s, EscherPropertyMetaData data)
		{
			EscherProperties.properties[(short)s] = data;
		}

		// Token: 0x06000872 RID: 2162 RVA: 0x00022691 File Offset: 0x00020891
		private static EscherPropertyMetaData GetData(string propName, byte type)
		{
			return new EscherPropertyMetaData(propName, type);
		}

		// Token: 0x06000873 RID: 2163 RVA: 0x0002269A File Offset: 0x0002089A
		private static EscherPropertyMetaData GetData(string propName)
		{
			return new EscherPropertyMetaData(propName);
		}

		// Token: 0x06000874 RID: 2164 RVA: 0x000226A4 File Offset: 0x000208A4
		public static string GetPropertyName(short propertyId)
		{
			EscherProperties.InitProps();
			EscherPropertyMetaData escherPropertyMetaData = (EscherPropertyMetaData)EscherProperties.properties[propertyId];
			if (escherPropertyMetaData != null)
			{
				return escherPropertyMetaData.Description;
			}
			return "unknown";
		}

		// Token: 0x06000875 RID: 2165 RVA: 0x000226DC File Offset: 0x000208DC
		public static byte GetPropertyType(short propertyId)
		{
			EscherProperties.InitProps();
			EscherPropertyMetaData escherPropertyMetaData = (EscherPropertyMetaData)EscherProperties.properties[propertyId];
			if (escherPropertyMetaData != null)
			{
				return escherPropertyMetaData.Type;
			}
			return 0;
		}

		// Token: 0x04000549 RID: 1353
		public const short TRANSFORM__ROTATION = 4;

		// Token: 0x0400054A RID: 1354
		public const short PROTECTION__LOCKROTATION = 119;

		// Token: 0x0400054B RID: 1355
		public const short PROTECTION__LOCKASPECTRATIO = 120;

		// Token: 0x0400054C RID: 1356
		public const short PROTECTION__LOCKPOSITION = 121;

		// Token: 0x0400054D RID: 1357
		public const short PROTECTION__LOCKAGAINSTSELECT = 122;

		// Token: 0x0400054E RID: 1358
		public const short PROTECTION__LOCKCROPPING = 123;

		// Token: 0x0400054F RID: 1359
		public const short PROTECTION__LOCKVERTICES = 124;

		// Token: 0x04000550 RID: 1360
		public const short PROTECTION__LOCKTEXT = 125;

		// Token: 0x04000551 RID: 1361
		public const short PROTECTION__LOCKADJUSTHANDLES = 126;

		// Token: 0x04000552 RID: 1362
		public const short PROTECTION__LOCKAGAINSTGROUPING = 127;

		// Token: 0x04000553 RID: 1363
		public const short TEXT__TEXTID = 128;

		// Token: 0x04000554 RID: 1364
		public const short TEXT__TEXTLEFT = 129;

		// Token: 0x04000555 RID: 1365
		public const short TEXT__TEXTTOP = 130;

		// Token: 0x04000556 RID: 1366
		public const short TEXT__TEXTRIGHT = 131;

		// Token: 0x04000557 RID: 1367
		public const short TEXT__TEXTBOTTOM = 132;

		// Token: 0x04000558 RID: 1368
		public const short TEXT__WRAPTEXT = 133;

		// Token: 0x04000559 RID: 1369
		public const short TEXT__SCALETEXT = 134;

		// Token: 0x0400055A RID: 1370
		public const short TEXT__ANCHORTEXT = 135;

		// Token: 0x0400055B RID: 1371
		public const short TEXT__TEXTFLOW = 136;

		// Token: 0x0400055C RID: 1372
		public const short TEXT__FONTROTATION = 137;

		// Token: 0x0400055D RID: 1373
		public const short TEXT__IDOFNEXTSHAPE = 138;

		// Token: 0x0400055E RID: 1374
		public const short TEXT__BIDIR = 139;

		// Token: 0x0400055F RID: 1375
		public const short TEXT__SINGLECLICKSELECTS = 187;

		// Token: 0x04000560 RID: 1376
		public const short TEXT__USEHOSTMARGINS = 188;

		// Token: 0x04000561 RID: 1377
		public const short TEXT__ROTATETEXTWITHSHAPE = 189;

		// Token: 0x04000562 RID: 1378
		public const short TEXT__SIZESHAPETOFITTEXT = 190;

		// Token: 0x04000563 RID: 1379
		public const short TEXT__SIZE_TEXT_TO_FIT_SHAPE = 191;

		// Token: 0x04000564 RID: 1380
		public const short GEOTEXT__UNICODE = 192;

		// Token: 0x04000565 RID: 1381
		public const short GEOTEXT__RTFTEXT = 193;

		// Token: 0x04000566 RID: 1382
		public const short GEOTEXT__ALIGNMENTONCURVE = 194;

		// Token: 0x04000567 RID: 1383
		public const short GEOTEXT__DEFAULTPOINTSIZE = 195;

		// Token: 0x04000568 RID: 1384
		public const short GEOTEXT__TEXTSPACING = 196;

		// Token: 0x04000569 RID: 1385
		public const short GEOTEXT__FONTFAMILYNAME = 197;

		// Token: 0x0400056A RID: 1386
		public const short GEOTEXT__REVERSEROWORDER = 240;

		// Token: 0x0400056B RID: 1387
		public const short GEOTEXT__HASTEXTEFFECT = 241;

		// Token: 0x0400056C RID: 1388
		public const short GEOTEXT__ROTATECHARACTERS = 242;

		// Token: 0x0400056D RID: 1389
		public const short GEOTEXT__KERNCHARACTERS = 243;

		// Token: 0x0400056E RID: 1390
		public const short GEOTEXT__TIGHTORTRACK = 244;

		// Token: 0x0400056F RID: 1391
		public const short GEOTEXT__STRETCHTOFITSHAPE = 245;

		// Token: 0x04000570 RID: 1392
		public const short GEOTEXT__CHARBOUNDINGBOX = 246;

		// Token: 0x04000571 RID: 1393
		public const short GEOTEXT__SCALETEXTONPATH = 247;

		// Token: 0x04000572 RID: 1394
		public const short GEOTEXT__STRETCHCHARHEIGHT = 248;

		// Token: 0x04000573 RID: 1395
		public const short GEOTEXT__NOMEASUREALONGPATH = 249;

		// Token: 0x04000574 RID: 1396
		public const short GEOTEXT__BOLDFONT = 250;

		// Token: 0x04000575 RID: 1397
		public const short GEOTEXT__ITALICFONT = 251;

		// Token: 0x04000576 RID: 1398
		public const short GEOTEXT__UNDERLINEFONT = 252;

		// Token: 0x04000577 RID: 1399
		public const short GEOTEXT__SHADOWFONT = 253;

		// Token: 0x04000578 RID: 1400
		public const short GEOTEXT__SMALLCAPSFONT = 254;

		// Token: 0x04000579 RID: 1401
		public const short GEOTEXT__STRIKETHROUGHFONT = 255;

		// Token: 0x0400057A RID: 1402
		public const short BLIP__CROPFROMTOP = 256;

		// Token: 0x0400057B RID: 1403
		public const short BLIP__CROPFROMBOTTOM = 257;

		// Token: 0x0400057C RID: 1404
		public const short BLIP__CROPFROMLEFT = 258;

		// Token: 0x0400057D RID: 1405
		public const short BLIP__CROPFROMRIGHT = 259;

		// Token: 0x0400057E RID: 1406
		public const short BLIP__BLIPTODISPLAY = 260;

		// Token: 0x0400057F RID: 1407
		public const short BLIP__BLIPFILENAME = 261;

		// Token: 0x04000580 RID: 1408
		public const short BLIP__BLIPFLAGS = 262;

		// Token: 0x04000581 RID: 1409
		public const short BLIP__TRANSPARENTCOLOR = 263;

		// Token: 0x04000582 RID: 1410
		public const short BLIP__CONTRASTSetTING = 264;

		// Token: 0x04000583 RID: 1411
		public const short BLIP__BRIGHTNESSSetTING = 265;

		// Token: 0x04000584 RID: 1412
		public const short BLIP__GAMMA = 266;

		// Token: 0x04000585 RID: 1413
		public const short BLIP__PICTUREID = 267;

		// Token: 0x04000586 RID: 1414
		public const short BLIP__DOUBLEMOD = 268;

		// Token: 0x04000587 RID: 1415
		public const short BLIP__PICTUREFillMOD = 269;

		// Token: 0x04000588 RID: 1416
		public const short BLIP__PICTURELINE = 270;

		// Token: 0x04000589 RID: 1417
		public const short BLIP__PRINTBLIP = 271;

		// Token: 0x0400058A RID: 1418
		public const short BLIP__PRINTBLIPFILENAME = 272;

		// Token: 0x0400058B RID: 1419
		public const short BLIP__PRINTFLAGS = 273;

		// Token: 0x0400058C RID: 1420
		public const short BLIP__NOHITTESTPICTURE = 316;

		// Token: 0x0400058D RID: 1421
		public const short BLIP__PICTUREGRAY = 317;

		// Token: 0x0400058E RID: 1422
		public const short BLIP__PICTUREBILEVEL = 318;

		// Token: 0x0400058F RID: 1423
		public const short BLIP__PICTUREACTIVE = 319;

		// Token: 0x04000590 RID: 1424
		public const short GEOMETRY__LEFT = 320;

		// Token: 0x04000591 RID: 1425
		public const short GEOMETRY__TOP = 321;

		// Token: 0x04000592 RID: 1426
		public const short GEOMETRY__RIGHT = 322;

		// Token: 0x04000593 RID: 1427
		public const short GEOMETRY__BOTTOM = 323;

		// Token: 0x04000594 RID: 1428
		public const short GEOMETRY__SHAPEPATH = 324;

		// Token: 0x04000595 RID: 1429
		public const short GEOMETRY__VERTICES = 325;

		// Token: 0x04000596 RID: 1430
		public const short GEOMETRY__SEGMENTINFO = 326;

		// Token: 0x04000597 RID: 1431
		public const short GEOMETRY__ADJUSTVALUE = 327;

		// Token: 0x04000598 RID: 1432
		public const short GEOMETRY__ADJUST2VALUE = 328;

		// Token: 0x04000599 RID: 1433
		public const short GEOMETRY__ADJUST3VALUE = 329;

		// Token: 0x0400059A RID: 1434
		public const short GEOMETRY__ADJUST4VALUE = 330;

		// Token: 0x0400059B RID: 1435
		public const short GEOMETRY__ADJUST5VALUE = 331;

		// Token: 0x0400059C RID: 1436
		public const short GEOMETRY__ADJUST6VALUE = 332;

		// Token: 0x0400059D RID: 1437
		public const short GEOMETRY__ADJUST7VALUE = 333;

		// Token: 0x0400059E RID: 1438
		public const short GEOMETRY__ADJUST8VALUE = 334;

		// Token: 0x0400059F RID: 1439
		public const short GEOMETRY__ADJUST9VALUE = 335;

		// Token: 0x040005A0 RID: 1440
		public const short GEOMETRY__ADJUST10VALUE = 336;

		// Token: 0x040005A1 RID: 1441
		public const short GEOMETRY__SHADOWok = 378;

		// Token: 0x040005A2 RID: 1442
		public const short GEOMETRY__3DOK = 379;

		// Token: 0x040005A3 RID: 1443
		public const short GEOMETRY__LINEOK = 380;

		// Token: 0x040005A4 RID: 1444
		public const short GEOMETRY__GEOTEXTOK = 381;

		// Token: 0x040005A5 RID: 1445
		public const short GEOMETRY__FILLSHADESHAPEOK = 382;

		// Token: 0x040005A6 RID: 1446
		public const short GEOMETRY__FILLOK = 383;

		// Token: 0x040005A7 RID: 1447
		public const short FILL__FILLTYPE = 384;

		// Token: 0x040005A8 RID: 1448
		public const short FILL__FILLCOLOR = 385;

		// Token: 0x040005A9 RID: 1449
		public const short FILL__FILLOPACITY = 386;

		// Token: 0x040005AA RID: 1450
		public const short FILL__FILLBACKCOLOR = 387;

		// Token: 0x040005AB RID: 1451
		public const short FILL__BACKOPACITY = 388;

		// Token: 0x040005AC RID: 1452
		public const short FILL__CRMOD = 389;

		// Token: 0x040005AD RID: 1453
		public const short FILL__PATTERNTEXTURE = 390;

		// Token: 0x040005AE RID: 1454
		public const short FILL__BLIPFILENAME = 391;

		// Token: 0x040005AF RID: 1455
		public const short FILL__BLIPFLAGS = 392;

		// Token: 0x040005B0 RID: 1456
		public const short FILL__WIDTH = 393;

		// Token: 0x040005B1 RID: 1457
		public const short FILL__HEIGHT = 394;

		// Token: 0x040005B2 RID: 1458
		public const short FILL__ANGLE = 395;

		// Token: 0x040005B3 RID: 1459
		public const short FILL__FOCUS = 396;

		// Token: 0x040005B4 RID: 1460
		public const short FILL__TOLEFT = 397;

		// Token: 0x040005B5 RID: 1461
		public const short FILL__TOTOP = 398;

		// Token: 0x040005B6 RID: 1462
		public const short FILL__TORIGHT = 399;

		// Token: 0x040005B7 RID: 1463
		public const short FILL__TOBOTTOM = 400;

		// Token: 0x040005B8 RID: 1464
		public const short FILL__RECTLEFT = 401;

		// Token: 0x040005B9 RID: 1465
		public const short FILL__RECTTOP = 402;

		// Token: 0x040005BA RID: 1466
		public const short FILL__RECTRIGHT = 403;

		// Token: 0x040005BB RID: 1467
		public const short FILL__RECTBOTTOM = 404;

		// Token: 0x040005BC RID: 1468
		public const short FILL__DZTYPE = 405;

		// Token: 0x040005BD RID: 1469
		public const short FILL__SHADEPRESet = 406;

		// Token: 0x040005BE RID: 1470
		public const short FILL__SHADECOLORS = 407;

		// Token: 0x040005BF RID: 1471
		public const short FILL__ORIGINX = 408;

		// Token: 0x040005C0 RID: 1472
		public const short FILL__ORIGINY = 409;

		// Token: 0x040005C1 RID: 1473
		public const short FILL__SHAPEORIGINX = 410;

		// Token: 0x040005C2 RID: 1474
		public const short FILL__SHAPEORIGINY = 411;

		// Token: 0x040005C3 RID: 1475
		public const short FILL__SHADETYPE = 412;

		// Token: 0x040005C4 RID: 1476
		public const short FILL__FILLED = 443;

		// Token: 0x040005C5 RID: 1477
		public const short FILL__HITTESTFILL = 444;

		// Token: 0x040005C6 RID: 1478
		public const short FILL__SHAPE = 445;

		// Token: 0x040005C7 RID: 1479
		public const short FILL__USERECT = 446;

		// Token: 0x040005C8 RID: 1480
		public const short FILL__NOFILLHITTEST = 447;

		// Token: 0x040005C9 RID: 1481
		public const short LINESTYLE__COLOR = 448;

		// Token: 0x040005CA RID: 1482
		public const short LINESTYLE__OPACITY = 449;

		// Token: 0x040005CB RID: 1483
		public const short LINESTYLE__BACKCOLOR = 450;

		// Token: 0x040005CC RID: 1484
		public const short LINESTYLE__CRMOD = 451;

		// Token: 0x040005CD RID: 1485
		public const short LINESTYLE__LINETYPE = 452;

		// Token: 0x040005CE RID: 1486
		public const short LINESTYLE__FILLBLIP = 453;

		// Token: 0x040005CF RID: 1487
		public const short LINESTYLE__FILLBLIPNAME = 454;

		// Token: 0x040005D0 RID: 1488
		public const short LINESTYLE__FILLBLIPFLAGS = 455;

		// Token: 0x040005D1 RID: 1489
		public const short LINESTYLE__FILLWIDTH = 456;

		// Token: 0x040005D2 RID: 1490
		public const short LINESTYLE__FILLHEIGHT = 457;

		// Token: 0x040005D3 RID: 1491
		public const short LINESTYLE__FILLDZTYPE = 458;

		// Token: 0x040005D4 RID: 1492
		public const short LINESTYLE__LINEWIDTH = 459;

		// Token: 0x040005D5 RID: 1493
		public const short LINESTYLE__LINEMITERLIMIT = 460;

		// Token: 0x040005D6 RID: 1494
		public const short LINESTYLE__LINESTYLE = 461;

		// Token: 0x040005D7 RID: 1495
		public const short LINESTYLE__LINEDASHING = 462;

		// Token: 0x040005D8 RID: 1496
		public const short LINESTYLE__LINEDASHSTYLE = 463;

		// Token: 0x040005D9 RID: 1497
		public const short LINESTYLE__LINESTARTARROWHEAD = 464;

		// Token: 0x040005DA RID: 1498
		public const short LINESTYLE__LINEENDARROWHEAD = 465;

		// Token: 0x040005DB RID: 1499
		public const short LINESTYLE__LINESTARTARROWWIDTH = 466;

		// Token: 0x040005DC RID: 1500
		public const short LINESTYLE__LINEESTARTARROWLength = 467;

		// Token: 0x040005DD RID: 1501
		public const short LINESTYLE__LINEENDARROWWIDTH = 468;

		// Token: 0x040005DE RID: 1502
		public const short LINESTYLE__LINEENDARROWLength = 469;

		// Token: 0x040005DF RID: 1503
		public const short LINESTYLE__LINEJOINSTYLE = 470;

		// Token: 0x040005E0 RID: 1504
		public const short LINESTYLE__LINEENDCAPSTYLE = 471;

		// Token: 0x040005E1 RID: 1505
		public const short LINESTYLE__ARROWHEADSOK = 507;

		// Token: 0x040005E2 RID: 1506
		public const short LINESTYLE__ANYLINE = 508;

		// Token: 0x040005E3 RID: 1507
		public const short LINESTYLE__HITLINETEST = 509;

		// Token: 0x040005E4 RID: 1508
		public const short LINESTYLE__LINEFILLSHAPE = 510;

		// Token: 0x040005E5 RID: 1509
		public const short LINESTYLE__NOLINEDRAWDASH = 511;

		// Token: 0x040005E6 RID: 1510
		public const short SHADOWSTYLE__TYPE = 512;

		// Token: 0x040005E7 RID: 1511
		public const short SHADOWSTYLE__COLOR = 513;

		// Token: 0x040005E8 RID: 1512
		public const short SHADOWSTYLE__HIGHLIGHT = 514;

		// Token: 0x040005E9 RID: 1513
		public const short SHADOWSTYLE__CRMOD = 515;

		// Token: 0x040005EA RID: 1514
		public const short SHADOWSTYLE__OPACITY = 516;

		// Token: 0x040005EB RID: 1515
		public const short SHADOWSTYLE__OFFSetX = 517;

		// Token: 0x040005EC RID: 1516
		public const short SHADOWSTYLE__OFFSetY = 518;

		// Token: 0x040005ED RID: 1517
		public const short SHADOWSTYLE__SECONDOFFSetX = 519;

		// Token: 0x040005EE RID: 1518
		public const short SHADOWSTYLE__SECONDOFFSetY = 520;

		// Token: 0x040005EF RID: 1519
		public const short SHADOWSTYLE__SCALEXTOX = 521;

		// Token: 0x040005F0 RID: 1520
		public const short SHADOWSTYLE__SCALEYTOX = 522;

		// Token: 0x040005F1 RID: 1521
		public const short SHADOWSTYLE__SCALEXTOY = 523;

		// Token: 0x040005F2 RID: 1522
		public const short SHADOWSTYLE__SCALEYTOY = 524;

		// Token: 0x040005F3 RID: 1523
		public const short SHADOWSTYLE__PERSPECTIVEX = 525;

		// Token: 0x040005F4 RID: 1524
		public const short SHADOWSTYLE__PERSPECTIVEY = 526;

		// Token: 0x040005F5 RID: 1525
		public const short SHADOWSTYLE__WEIGHT = 527;

		// Token: 0x040005F6 RID: 1526
		public const short SHADOWSTYLE__ORIGINX = 528;

		// Token: 0x040005F7 RID: 1527
		public const short SHADOWSTYLE__ORIGINY = 529;

		// Token: 0x040005F8 RID: 1528
		public const short SHADOWSTYLE__SHADOW = 574;

		// Token: 0x040005F9 RID: 1529
		public const short SHADOWSTYLE__SHADOWOBSURED = 575;

		// Token: 0x040005FA RID: 1530
		public const short PERSPECTIVE__TYPE = 576;

		// Token: 0x040005FB RID: 1531
		public const short PERSPECTIVE__OFFSetX = 577;

		// Token: 0x040005FC RID: 1532
		public const short PERSPECTIVE__OFFSetY = 578;

		// Token: 0x040005FD RID: 1533
		public const short PERSPECTIVE__SCALEXTOX = 579;

		// Token: 0x040005FE RID: 1534
		public const short PERSPECTIVE__SCALEYTOX = 580;

		// Token: 0x040005FF RID: 1535
		public const short PERSPECTIVE__SCALEXTOY = 581;

		// Token: 0x04000600 RID: 1536
		public const short PERSPECTIVE__SCALEYTOY = 582;

		// Token: 0x04000601 RID: 1537
		public const short PERSPECTIVE__PERSPECTIVEX = 583;

		// Token: 0x04000602 RID: 1538
		public const short PERSPECTIVE__PERSPECTIVEY = 584;

		// Token: 0x04000603 RID: 1539
		public const short PERSPECTIVE__WEIGHT = 585;

		// Token: 0x04000604 RID: 1540
		public const short PERSPECTIVE__ORIGINX = 586;

		// Token: 0x04000605 RID: 1541
		public const short PERSPECTIVE__ORIGINY = 587;

		// Token: 0x04000606 RID: 1542
		public const short PERSPECTIVE__PERSPECTIVEON = 639;

		// Token: 0x04000607 RID: 1543
		public const short THREED__SPECULARAMOUNT = 640;

		// Token: 0x04000608 RID: 1544
		public const short THREED__DIFFUSEAMOUNT = 661;

		// Token: 0x04000609 RID: 1545
		public const short THREED__SHININESS = 662;

		// Token: 0x0400060A RID: 1546
		public const short THREED__EDGetHICKNESS = 663;

		// Token: 0x0400060B RID: 1547
		public const short THREED__EXTRUDEFORWARD = 664;

		// Token: 0x0400060C RID: 1548
		public const short THREED__EXTRUDEBACKWARD = 665;

		// Token: 0x0400060D RID: 1549
		public const short THREED__EXTRUDEPLANE = 666;

		// Token: 0x0400060E RID: 1550
		public const short THREED__EXTRUSIONCOLOR = 667;

		// Token: 0x0400060F RID: 1551
		public const short THREED__CRMOD = 648;

		// Token: 0x04000610 RID: 1552
		public const short THREED__3DEFFECT = 700;

		// Token: 0x04000611 RID: 1553
		public const short THREED__METALLIC = 701;

		// Token: 0x04000612 RID: 1554
		public const short THREED__USEEXTRUSIONCOLOR = 702;

		// Token: 0x04000613 RID: 1555
		public const short THREED__LIGHTFACE = 703;

		// Token: 0x04000614 RID: 1556
		public const short THREEDSTYLE__YROTATIONANGLE = 704;

		// Token: 0x04000615 RID: 1557
		public const short THREEDSTYLE__XROTATIONANGLE = 705;

		// Token: 0x04000616 RID: 1558
		public const short THREEDSTYLE__ROTATIONAXISX = 706;

		// Token: 0x04000617 RID: 1559
		public const short THREEDSTYLE__ROTATIONAXISY = 707;

		// Token: 0x04000618 RID: 1560
		public const short THREEDSTYLE__ROTATIONAXISZ = 708;

		// Token: 0x04000619 RID: 1561
		public const short THREEDSTYLE__ROTATIONANGLE = 709;

		// Token: 0x0400061A RID: 1562
		public const short THREEDSTYLE__ROTATIONCENTERX = 710;

		// Token: 0x0400061B RID: 1563
		public const short THREEDSTYLE__ROTATIONCENTERY = 711;

		// Token: 0x0400061C RID: 1564
		public const short THREEDSTYLE__ROTATIONCENTERZ = 712;

		// Token: 0x0400061D RID: 1565
		public const short THREEDSTYLE__RENDERMODE = 713;

		// Token: 0x0400061E RID: 1566
		public const short THREEDSTYLE__TOLERANCE = 714;

		// Token: 0x0400061F RID: 1567
		public const short THREEDSTYLE__XVIEWPOINT = 715;

		// Token: 0x04000620 RID: 1568
		public const short THREEDSTYLE__YVIEWPOINT = 716;

		// Token: 0x04000621 RID: 1569
		public const short THREEDSTYLE__ZVIEWPOINT = 717;

		// Token: 0x04000622 RID: 1570
		public const short THREEDSTYLE__ORIGINX = 718;

		// Token: 0x04000623 RID: 1571
		public const short THREEDSTYLE__ORIGINY = 719;

		// Token: 0x04000624 RID: 1572
		public const short THREEDSTYLE__SKEWANGLE = 720;

		// Token: 0x04000625 RID: 1573
		public const short THREEDSTYLE__SKEWAMOUNT = 721;

		// Token: 0x04000626 RID: 1574
		public const short THREEDSTYLE__AMBIENTINTENSITY = 722;

		// Token: 0x04000627 RID: 1575
		public const short THREEDSTYLE__KEYX = 723;

		// Token: 0x04000628 RID: 1576
		public const short THREEDSTYLE__KEYY = 724;

		// Token: 0x04000629 RID: 1577
		public const short THREEDSTYLE__KEYZ = 725;

		// Token: 0x0400062A RID: 1578
		public const short THREEDSTYLE__KEYINTENSITY = 726;

		// Token: 0x0400062B RID: 1579
		public const short THREEDSTYLE__FillX = 727;

		// Token: 0x0400062C RID: 1580
		public const short THREEDSTYLE__FillY = 728;

		// Token: 0x0400062D RID: 1581
		public const short THREEDSTYLE__FillZ = 729;

		// Token: 0x0400062E RID: 1582
		public const short THREEDSTYLE__FillINTENSITY = 730;

		// Token: 0x0400062F RID: 1583
		public const short THREEDSTYLE__CONSTRAINROTATION = 763;

		// Token: 0x04000630 RID: 1584
		public const short THREEDSTYLE__ROTATIONCENTERAUTO = 764;

		// Token: 0x04000631 RID: 1585
		public const short THREEDSTYLE__PARALLEL = 765;

		// Token: 0x04000632 RID: 1586
		public const short THREEDSTYLE__KEYHARSH = 766;

		// Token: 0x04000633 RID: 1587
		public const short THREEDSTYLE__FillHARSH = 767;

		// Token: 0x04000634 RID: 1588
		public const short SHAPE__MASTER = 769;

		// Token: 0x04000635 RID: 1589
		public const short SHAPE__CONNECTORSTYLE = 771;

		// Token: 0x04000636 RID: 1590
		public const short SHAPE__BLACKANDWHITESetTINGS = 772;

		// Token: 0x04000637 RID: 1591
		public const short SHAPE__WMODEPUREBW = 773;

		// Token: 0x04000638 RID: 1592
		public const short SHAPE__WMODEBW = 774;

		// Token: 0x04000639 RID: 1593
		public const short SHAPE__OLEICON = 826;

		// Token: 0x0400063A RID: 1594
		public const short SHAPE__PREFERRELATIVERESIZE = 827;

		// Token: 0x0400063B RID: 1595
		public const short SHAPE__LOCKSHAPETYPE = 828;

		// Token: 0x0400063C RID: 1596
		public const short SHAPE__DELETEATTACHEDOBJECT = 830;

		// Token: 0x0400063D RID: 1597
		public const short SHAPE__BACKGROUNDSHAPE = 831;

		// Token: 0x0400063E RID: 1598
		public const short CALLOUT__CALLOUTTYPE = 832;

		// Token: 0x0400063F RID: 1599
		public const short CALLOUT__XYCALLOUTGAP = 833;

		// Token: 0x04000640 RID: 1600
		public const short CALLOUT__CALLOUTANGLE = 834;

		// Token: 0x04000641 RID: 1601
		public const short CALLOUT__CALLOUTDROPTYPE = 835;

		// Token: 0x04000642 RID: 1602
		public const short CALLOUT__CALLOUTDROPSPECIFIED = 836;

		// Token: 0x04000643 RID: 1603
		public const short CALLOUT__CALLOUTLENGTHSPECIFIED = 837;

		// Token: 0x04000644 RID: 1604
		public const short CALLOUT__ISCALLOUT = 889;

		// Token: 0x04000645 RID: 1605
		public const short CALLOUT__CALLOUTACCENTBAR = 890;

		// Token: 0x04000646 RID: 1606
		public const short CALLOUT__CALLOUTTEXTBORDER = 891;

		// Token: 0x04000647 RID: 1607
		public const short CALLOUT__CALLOUTMINUSX = 892;

		// Token: 0x04000648 RID: 1608
		public const short CALLOUT__CALLOUTMINUSY = 893;

		// Token: 0x04000649 RID: 1609
		public const short CALLOUT__DROPAUTO = 894;

		// Token: 0x0400064A RID: 1610
		public const short CALLOUT__LENGTHSPECIFIED = 895;

		// Token: 0x0400064B RID: 1611
		public const short GROUPSHAPE__SHAPENAME = 896;

		// Token: 0x0400064C RID: 1612
		public const short GROUPSHAPE__DESCRIPTION = 897;

		// Token: 0x0400064D RID: 1613
		public const short GROUPSHAPE__HYPERLINK = 898;

		// Token: 0x0400064E RID: 1614
		public const short GROUPSHAPE__WRAPPOLYGONVERTICES = 899;

		// Token: 0x0400064F RID: 1615
		public const short GROUPSHAPE__WRAPDISTLEFT = 900;

		// Token: 0x04000650 RID: 1616
		public const short GROUPSHAPE__WRAPDISTTOP = 901;

		// Token: 0x04000651 RID: 1617
		public const short GROUPSHAPE__WRAPDISTRIGHT = 902;

		// Token: 0x04000652 RID: 1618
		public const short GROUPSHAPE__WRAPDISTBOTTOM = 903;

		// Token: 0x04000653 RID: 1619
		public const short GROUPSHAPE__REGROUPID = 904;

		// Token: 0x04000654 RID: 1620
		public const short GROUPSHAPE__UNUSED906 = 906;

		// Token: 0x04000655 RID: 1621
		public const short GROUPSHAPE__TOOLTIP = 909;

		// Token: 0x04000656 RID: 1622
		public const short GROUPSHAPE__SCRIPT = 910;

		// Token: 0x04000657 RID: 1623
		public const short GROUPSHAPE__POSH = 911;

		// Token: 0x04000658 RID: 1624
		public const short GROUPSHAPE__POSRELH = 912;

		// Token: 0x04000659 RID: 1625
		public const short GROUPSHAPE__POSV = 913;

		// Token: 0x0400065A RID: 1626
		public const short GROUPSHAPE__POSRELV = 914;

		// Token: 0x0400065B RID: 1627
		public const short GROUPSHAPE__HR_PCT = 915;

		// Token: 0x0400065C RID: 1628
		public const short GROUPSHAPE__HR_ALIGN = 916;

		// Token: 0x0400065D RID: 1629
		public const short GROUPSHAPE__HR_HEIGHT = 917;

		// Token: 0x0400065E RID: 1630
		public const short GROUPSHAPE__HR_WIDTH = 918;

		// Token: 0x0400065F RID: 1631
		public const short GROUPSHAPE__SCRIPTEXT = 919;

		// Token: 0x04000660 RID: 1632
		public const short GROUPSHAPE__SCRIPTLANG = 920;

		// Token: 0x04000661 RID: 1633
		public const short GROUPSHAPE__BORDERTOPCOLOR = 923;

		// Token: 0x04000662 RID: 1634
		public const short GROUPSHAPE__BORDERLEFTCOLOR = 924;

		// Token: 0x04000663 RID: 1635
		public const short GROUPSHAPE__BORDERBOTTOMCOLOR = 925;

		// Token: 0x04000664 RID: 1636
		public const short GROUPSHAPE__BORDERRIGHTCOLOR = 926;

		// Token: 0x04000665 RID: 1637
		public const short GROUPSHAPE__TABLEPROPERTIES = 927;

		// Token: 0x04000666 RID: 1638
		public const short GROUPSHAPE__TABLEROWPROPERTIES = 928;

		// Token: 0x04000667 RID: 1639
		public const short GROUPSHAPE__WEBBOT = 933;

		// Token: 0x04000668 RID: 1640
		public const short GROUPSHAPE__METROBLOB = 937;

		// Token: 0x04000669 RID: 1641
		public const short GROUPSHAPE__ZORDER = 938;

		// Token: 0x0400066A RID: 1642
		public const short GROUPSHAPE__FLAGS = 959;

		// Token: 0x0400066B RID: 1643
		public const short GROUPSHAPE__EDITEDWRAP = 953;

		// Token: 0x0400066C RID: 1644
		public const short GROUPSHAPE__BEHINDDOCUMENT = 954;

		// Token: 0x0400066D RID: 1645
		public const short GROUPSHAPE__ONDBLCLICKNOTIFY = 955;

		// Token: 0x0400066E RID: 1646
		public const short GROUPSHAPE__ISBUTTON = 956;

		// Token: 0x0400066F RID: 1647
		public const short GROUPSHAPE__1DADJUSTMENT = 957;

		// Token: 0x04000670 RID: 1648
		public const short GROUPSHAPE__HIDDEN = 958;

		// Token: 0x04000671 RID: 1649
		public const short GROUPSHAPE__PRINT = 959;

		// Token: 0x04000672 RID: 1650
		private static Hashtable properties;
	}
}
