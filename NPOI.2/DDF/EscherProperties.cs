using System;
using System.Collections;

namespace NPOI.DDF
{
	// Token: 0x02000283 RID: 643
	public class EscherProperties
	{
		// Token: 0x06001750 RID: 5968 RVA: 0x00040138 File Offset: 0x0003E338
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
				EscherProperties.AddProp(382, EscherProperties.GetData("geometry.Fillshadeshapeok"));
				EscherProperties.AddProp(383, EscherProperties.GetData("geometry.Fillok", 1));
				EscherProperties.AddProp(384, EscherProperties.GetData("Fill.Filltype"));
				EscherProperties.AddProp(385, EscherProperties.GetData("Fill.Fillcolor", 2));
				EscherProperties.AddProp(386, EscherProperties.GetData("Fill.Fillopacity"));
				EscherProperties.AddProp(387, EscherProperties.GetData("Fill.Fillbackcolor", 2));
				EscherProperties.AddProp(388, EscherProperties.GetData("Fill.backopacity"));
				EscherProperties.AddProp(389, EscherProperties.GetData("Fill.crmod"));
				EscherProperties.AddProp(390, EscherProperties.GetData("Fill.patterntexture"));
				EscherProperties.AddProp(391, EscherProperties.GetData("Fill.blipfilename"));
				EscherProperties.AddProp(392, EscherProperties.GetData("Fill.blipflags"));
				EscherProperties.AddProp(393, EscherProperties.GetData("Fill.width"));
				EscherProperties.AddProp(394, EscherProperties.GetData("Fill.height"));
				EscherProperties.AddProp(395, EscherProperties.GetData("Fill.angle"));
				EscherProperties.AddProp(396, EscherProperties.GetData("Fill.focus"));
				EscherProperties.AddProp(397, EscherProperties.GetData("Fill.toleft"));
				EscherProperties.AddProp(398, EscherProperties.GetData("Fill.totop"));
				EscherProperties.AddProp(399, EscherProperties.GetData("Fill.toright"));
				EscherProperties.AddProp(400, EscherProperties.GetData("Fill.tobottom"));
				EscherProperties.AddProp(401, EscherProperties.GetData("Fill.rectleft"));
				EscherProperties.AddProp(402, EscherProperties.GetData("Fill.recttop"));
				EscherProperties.AddProp(403, EscherProperties.GetData("Fill.rectright"));
				EscherProperties.AddProp(404, EscherProperties.GetData("Fill.rectbottom"));
				EscherProperties.AddProp(405, EscherProperties.GetData("Fill.dztype"));
				EscherProperties.AddProp(406, EscherProperties.GetData("Fill.shadepReset"));
				EscherProperties.AddProp(407, EscherProperties.GetData("Fill.shadecolors", 5));
				EscherProperties.AddProp(408, EscherProperties.GetData("Fill.originx"));
				EscherProperties.AddProp(409, EscherProperties.GetData("Fill.originy"));
				EscherProperties.AddProp(410, EscherProperties.GetData("Fill.shapeoriginx"));
				EscherProperties.AddProp(411, EscherProperties.GetData("Fill.shapeoriginy"));
				EscherProperties.AddProp(412, EscherProperties.GetData("Fill.shadetype"));
				EscherProperties.AddProp(443, EscherProperties.GetData("Fill.Filled"));
				EscherProperties.AddProp(444, EscherProperties.GetData("Fill.hittestFill"));
				EscherProperties.AddProp(445, EscherProperties.GetData("Fill.shape"));
				EscherProperties.AddProp(446, EscherProperties.GetData("Fill.userect"));
				EscherProperties.AddProp(447, EscherProperties.GetData("Fill.noFillhittest", 1));
				EscherProperties.AddProp(448, EscherProperties.GetData("linestyle.color", 2));
				EscherProperties.AddProp(449, EscherProperties.GetData("linestyle.opacity"));
				EscherProperties.AddProp(450, EscherProperties.GetData("linestyle.backcolor", 2));
				EscherProperties.AddProp(451, EscherProperties.GetData("linestyle.crmod"));
				EscherProperties.AddProp(452, EscherProperties.GetData("linestyle.linetype"));
				EscherProperties.AddProp(453, EscherProperties.GetData("linestyle.Fillblip"));
				EscherProperties.AddProp(454, EscherProperties.GetData("linestyle.Fillblipname"));
				EscherProperties.AddProp(455, EscherProperties.GetData("linestyle.Fillblipflags"));
				EscherProperties.AddProp(456, EscherProperties.GetData("linestyle.Fillwidth"));
				EscherProperties.AddProp(457, EscherProperties.GetData("linestyle.Fillheight"));
				EscherProperties.AddProp(458, EscherProperties.GetData("linestyle.Filldztype"));
				EscherProperties.AddProp(459, EscherProperties.GetData("linestyle.linewidth"));
				EscherProperties.AddProp(460, EscherProperties.GetData("linestyle.linemiterlimit"));
				EscherProperties.AddProp(461, EscherProperties.GetData("linestyle.linestyle"));
				EscherProperties.AddProp(462, EscherProperties.GetData("linestyle.linedashing"));
				EscherProperties.AddProp(463, EscherProperties.GetData("linestyle.linedashstyle", 5));
				EscherProperties.AddProp(464, EscherProperties.GetData("linestyle.linestartarrowhead"));
				EscherProperties.AddProp(465, EscherProperties.GetData("linestyle.lineendarrowhead"));
				EscherProperties.AddProp(466, EscherProperties.GetData("linestyle.linestartarrowwidth"));
				EscherProperties.AddProp(467, EscherProperties.GetData("linestyle.lineestartarrowLength"));
				EscherProperties.AddProp(468, EscherProperties.GetData("linestyle.lineendarrowwidth"));
				EscherProperties.AddProp(469, EscherProperties.GetData("linestyle.lineendarrowLength"));
				EscherProperties.AddProp(470, EscherProperties.GetData("linestyle.linejoinstyle"));
				EscherProperties.AddProp(471, EscherProperties.GetData("linestyle.lineendcapstyle"));
				EscherProperties.AddProp(507, EscherProperties.GetData("linestyle.arrowheadsok"));
				EscherProperties.AddProp(508, EscherProperties.GetData("linestyle.anyline"));
				EscherProperties.AddProp(509, EscherProperties.GetData("linestyle.hitlinetest"));
				EscherProperties.AddProp(510, EscherProperties.GetData("linestyle.lineFillshape"));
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
				EscherProperties.AddProp(727, EscherProperties.GetData("3dstyle.Fillx"));
				EscherProperties.AddProp(728, EscherProperties.GetData("3dstyle.Filly"));
				EscherProperties.AddProp(729, EscherProperties.GetData("3dstyle.Fillz"));
				EscherProperties.AddProp(730, EscherProperties.GetData("3dstyle.Fillintensity"));
				EscherProperties.AddProp(763, EscherProperties.GetData("3dstyle.constrainrotation"));
				EscherProperties.AddProp(764, EscherProperties.GetData("3dstyle.rotationcenterauto"));
				EscherProperties.AddProp(765, EscherProperties.GetData("3dstyle.parallel"));
				EscherProperties.AddProp(766, EscherProperties.GetData("3dstyle.keyharsh"));
				EscherProperties.AddProp(767, EscherProperties.GetData("3dstyle.Fillharsh"));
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
				EscherProperties.AddProp(837, EscherProperties.GetData("callout.calloutLengthspecified"));
				EscherProperties.AddProp(889, EscherProperties.GetData("callout.iscallout"));
				EscherProperties.AddProp(890, EscherProperties.GetData("callout.calloutaccentbar"));
				EscherProperties.AddProp(891, EscherProperties.GetData("callout.callouttextborder"));
				EscherProperties.AddProp(892, EscherProperties.GetData("callout.calloutminusx"));
				EscherProperties.AddProp(893, EscherProperties.GetData("callout.calloutminusy"));
				EscherProperties.AddProp(894, EscherProperties.GetData("callout.dropauto"));
				EscherProperties.AddProp(895, EscherProperties.GetData("callout.Lengthspecified"));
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

		// Token: 0x06001751 RID: 5969 RVA: 0x000416B5 File Offset: 0x0003F8B5
		private static void AddProp(int s, EscherPropertyMetaData data)
		{
			EscherProperties.properties[(short)s] = data;
		}

		// Token: 0x06001752 RID: 5970 RVA: 0x000416C9 File Offset: 0x0003F8C9
		private static EscherPropertyMetaData GetData(string propName, byte type)
		{
			return new EscherPropertyMetaData(propName, type);
		}

		// Token: 0x06001753 RID: 5971 RVA: 0x000416D2 File Offset: 0x0003F8D2
		private static EscherPropertyMetaData GetData(string propName)
		{
			return new EscherPropertyMetaData(propName);
		}

		// Token: 0x06001754 RID: 5972 RVA: 0x000416DC File Offset: 0x0003F8DC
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

		// Token: 0x06001755 RID: 5973 RVA: 0x00041714 File Offset: 0x0003F914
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

		// Token: 0x04000A29 RID: 2601
		public const short TRANSFORM__ROTATION = 4;

		// Token: 0x04000A2A RID: 2602
		public const short PROTECTION__LOCKROTATION = 119;

		// Token: 0x04000A2B RID: 2603
		public const short PROTECTION__LOCKASPECTRATIO = 120;

		// Token: 0x04000A2C RID: 2604
		public const short PROTECTION__LOCKPOSITION = 121;

		// Token: 0x04000A2D RID: 2605
		public const short PROTECTION__LOCKAGAINSTSELECT = 122;

		// Token: 0x04000A2E RID: 2606
		public const short PROTECTION__LOCKCROPPING = 123;

		// Token: 0x04000A2F RID: 2607
		public const short PROTECTION__LOCKVERTICES = 124;

		// Token: 0x04000A30 RID: 2608
		public const short PROTECTION__LOCKTEXT = 125;

		// Token: 0x04000A31 RID: 2609
		public const short PROTECTION__LOCKADJUSTHANDLES = 126;

		// Token: 0x04000A32 RID: 2610
		public const short PROTECTION__LOCKAGAINSTGROUPING = 127;

		// Token: 0x04000A33 RID: 2611
		public const short TEXT__TEXTID = 128;

		// Token: 0x04000A34 RID: 2612
		public const short TEXT__TEXTLEFT = 129;

		// Token: 0x04000A35 RID: 2613
		public const short TEXT__TEXTTOP = 130;

		// Token: 0x04000A36 RID: 2614
		public const short TEXT__TEXTRIGHT = 131;

		// Token: 0x04000A37 RID: 2615
		public const short TEXT__TEXTBOTTOM = 132;

		// Token: 0x04000A38 RID: 2616
		public const short TEXT__WRAPTEXT = 133;

		// Token: 0x04000A39 RID: 2617
		public const short TEXT__SCALETEXT = 134;

		// Token: 0x04000A3A RID: 2618
		public const short TEXT__ANCHORTEXT = 135;

		// Token: 0x04000A3B RID: 2619
		public const short TEXT__TEXTFLOW = 136;

		// Token: 0x04000A3C RID: 2620
		public const short TEXT__FONTROTATION = 137;

		// Token: 0x04000A3D RID: 2621
		public const short TEXT__IDOFNEXTSHAPE = 138;

		// Token: 0x04000A3E RID: 2622
		public const short TEXT__BIDIR = 139;

		// Token: 0x04000A3F RID: 2623
		public const short TEXT__SINGLECLICKSELECTS = 187;

		// Token: 0x04000A40 RID: 2624
		public const short TEXT__USEHOSTMARGINS = 188;

		// Token: 0x04000A41 RID: 2625
		public const short TEXT__ROTATETEXTWITHSHAPE = 189;

		// Token: 0x04000A42 RID: 2626
		public const short TEXT__SIZESHAPETOFITTEXT = 190;

		// Token: 0x04000A43 RID: 2627
		public const short TEXT__SIZE_TEXT_TO_FIT_SHAPE = 191;

		// Token: 0x04000A44 RID: 2628
		public const short GEOTEXT__UNICODE = 192;

		// Token: 0x04000A45 RID: 2629
		public const short GEOTEXT__RTFTEXT = 193;

		// Token: 0x04000A46 RID: 2630
		public const short GEOTEXT__ALIGNMENTONCURVE = 194;

		// Token: 0x04000A47 RID: 2631
		public const short GEOTEXT__DEFAULTPOINTSIZE = 195;

		// Token: 0x04000A48 RID: 2632
		public const short GEOTEXT__TEXTSPACING = 196;

		// Token: 0x04000A49 RID: 2633
		public const short GEOTEXT__FONTFAMILYNAME = 197;

		// Token: 0x04000A4A RID: 2634
		public const short GEOTEXT__REVERSEROWORDER = 240;

		// Token: 0x04000A4B RID: 2635
		public const short GEOTEXT__HASTEXTEFFECT = 241;

		// Token: 0x04000A4C RID: 2636
		public const short GEOTEXT__ROTATECHARACTERS = 242;

		// Token: 0x04000A4D RID: 2637
		public const short GEOTEXT__KERNCHARACTERS = 243;

		// Token: 0x04000A4E RID: 2638
		public const short GEOTEXT__TIGHTORTRACK = 244;

		// Token: 0x04000A4F RID: 2639
		public const short GEOTEXT__STRETCHTOFITSHAPE = 245;

		// Token: 0x04000A50 RID: 2640
		public const short GEOTEXT__CHARBOUNDINGBOX = 246;

		// Token: 0x04000A51 RID: 2641
		public const short GEOTEXT__SCALETEXTONPATH = 247;

		// Token: 0x04000A52 RID: 2642
		public const short GEOTEXT__STRETCHCHARHEIGHT = 248;

		// Token: 0x04000A53 RID: 2643
		public const short GEOTEXT__NOMEASUREALONGPATH = 249;

		// Token: 0x04000A54 RID: 2644
		public const short GEOTEXT__BOLDFONT = 250;

		// Token: 0x04000A55 RID: 2645
		public const short GEOTEXT__ITALICFONT = 251;

		// Token: 0x04000A56 RID: 2646
		public const short GEOTEXT__UNDERLINEFONT = 252;

		// Token: 0x04000A57 RID: 2647
		public const short GEOTEXT__SHADOWFONT = 253;

		// Token: 0x04000A58 RID: 2648
		public const short GEOTEXT__SMALLCAPSFONT = 254;

		// Token: 0x04000A59 RID: 2649
		public const short GEOTEXT__STRIKETHROUGHFONT = 255;

		// Token: 0x04000A5A RID: 2650
		public const short BLIP__CROPFROMTOP = 256;

		// Token: 0x04000A5B RID: 2651
		public const short BLIP__CROPFROMBOTTOM = 257;

		// Token: 0x04000A5C RID: 2652
		public const short BLIP__CROPFROMLEFT = 258;

		// Token: 0x04000A5D RID: 2653
		public const short BLIP__CROPFROMRIGHT = 259;

		// Token: 0x04000A5E RID: 2654
		public const short BLIP__BLIPTODISPLAY = 260;

		// Token: 0x04000A5F RID: 2655
		public const short BLIP__BLIPFILENAME = 261;

		// Token: 0x04000A60 RID: 2656
		public const short BLIP__BLIPFLAGS = 262;

		// Token: 0x04000A61 RID: 2657
		public const short BLIP__TRANSPARENTCOLOR = 263;

		// Token: 0x04000A62 RID: 2658
		public const short BLIP__CONTRASTSetTING = 264;

		// Token: 0x04000A63 RID: 2659
		public const short BLIP__BRIGHTNESSSetTING = 265;

		// Token: 0x04000A64 RID: 2660
		public const short BLIP__GAMMA = 266;

		// Token: 0x04000A65 RID: 2661
		public const short BLIP__PICTUREID = 267;

		// Token: 0x04000A66 RID: 2662
		public const short BLIP__DOUBLEMOD = 268;

		// Token: 0x04000A67 RID: 2663
		public const short BLIP__PICTUREFillMOD = 269;

		// Token: 0x04000A68 RID: 2664
		public const short BLIP__PICTURELINE = 270;

		// Token: 0x04000A69 RID: 2665
		public const short BLIP__PRINTBLIP = 271;

		// Token: 0x04000A6A RID: 2666
		public const short BLIP__PRINTBLIPFILENAME = 272;

		// Token: 0x04000A6B RID: 2667
		public const short BLIP__PRINTFLAGS = 273;

		// Token: 0x04000A6C RID: 2668
		public const short BLIP__NOHITTESTPICTURE = 316;

		// Token: 0x04000A6D RID: 2669
		public const short BLIP__PICTUREGRAY = 317;

		// Token: 0x04000A6E RID: 2670
		public const short BLIP__PICTUREBILEVEL = 318;

		// Token: 0x04000A6F RID: 2671
		public const short BLIP__PICTUREACTIVE = 319;

		// Token: 0x04000A70 RID: 2672
		public const short GEOMETRY__LEFT = 320;

		// Token: 0x04000A71 RID: 2673
		public const short GEOMETRY__TOP = 321;

		// Token: 0x04000A72 RID: 2674
		public const short GEOMETRY__RIGHT = 322;

		// Token: 0x04000A73 RID: 2675
		public const short GEOMETRY__BOTTOM = 323;

		// Token: 0x04000A74 RID: 2676
		public const short GEOMETRY__SHAPEPATH = 324;

		// Token: 0x04000A75 RID: 2677
		public const short GEOMETRY__VERTICES = 325;

		// Token: 0x04000A76 RID: 2678
		public const short GEOMETRY__SEGMENTINFO = 326;

		// Token: 0x04000A77 RID: 2679
		public const short GEOMETRY__ADJUSTVALUE = 327;

		// Token: 0x04000A78 RID: 2680
		public const short GEOMETRY__ADJUST2VALUE = 328;

		// Token: 0x04000A79 RID: 2681
		public const short GEOMETRY__ADJUST3VALUE = 329;

		// Token: 0x04000A7A RID: 2682
		public const short GEOMETRY__ADJUST4VALUE = 330;

		// Token: 0x04000A7B RID: 2683
		public const short GEOMETRY__ADJUST5VALUE = 331;

		// Token: 0x04000A7C RID: 2684
		public const short GEOMETRY__ADJUST6VALUE = 332;

		// Token: 0x04000A7D RID: 2685
		public const short GEOMETRY__ADJUST7VALUE = 333;

		// Token: 0x04000A7E RID: 2686
		public const short GEOMETRY__ADJUST8VALUE = 334;

		// Token: 0x04000A7F RID: 2687
		public const short GEOMETRY__ADJUST9VALUE = 335;

		// Token: 0x04000A80 RID: 2688
		public const short GEOMETRY__ADJUST10VALUE = 336;

		// Token: 0x04000A81 RID: 2689
		public const short GEOMETRY__SHADOWok = 378;

		// Token: 0x04000A82 RID: 2690
		public const short GEOMETRY__3DOK = 379;

		// Token: 0x04000A83 RID: 2691
		public const short GEOMETRY__LINEOK = 380;

		// Token: 0x04000A84 RID: 2692
		public const short GEOMETRY__GEOTEXTOK = 381;

		// Token: 0x04000A85 RID: 2693
		public const short GEOMETRY__FillSHADESHAPEOK = 382;

		// Token: 0x04000A86 RID: 2694
		public const short GEOMETRY__FillOK = 383;

		// Token: 0x04000A87 RID: 2695
		public const short Fill__FillTYPE = 384;

		// Token: 0x04000A88 RID: 2696
		public const short Fill__FillCOLOR = 385;

		// Token: 0x04000A89 RID: 2697
		public const short Fill__FillOPACITY = 386;

		// Token: 0x04000A8A RID: 2698
		public const short Fill__FillBACKCOLOR = 387;

		// Token: 0x04000A8B RID: 2699
		public const short Fill__BACKOPACITY = 388;

		// Token: 0x04000A8C RID: 2700
		public const short Fill__CRMOD = 389;

		// Token: 0x04000A8D RID: 2701
		public const short Fill__PATTERNTEXTURE = 390;

		// Token: 0x04000A8E RID: 2702
		public const short Fill__BLIPFILENAME = 391;

		// Token: 0x04000A8F RID: 2703
		public const short Fill__BLIPFLAGS = 392;

		// Token: 0x04000A90 RID: 2704
		public const short Fill__WIDTH = 393;

		// Token: 0x04000A91 RID: 2705
		public const short Fill__HEIGHT = 394;

		// Token: 0x04000A92 RID: 2706
		public const short Fill__ANGLE = 395;

		// Token: 0x04000A93 RID: 2707
		public const short Fill__FOCUS = 396;

		// Token: 0x04000A94 RID: 2708
		public const short Fill__TOLEFT = 397;

		// Token: 0x04000A95 RID: 2709
		public const short Fill__TOTOP = 398;

		// Token: 0x04000A96 RID: 2710
		public const short Fill__TORIGHT = 399;

		// Token: 0x04000A97 RID: 2711
		public const short Fill__TOBOTTOM = 400;

		// Token: 0x04000A98 RID: 2712
		public const short Fill__RECTLEFT = 401;

		// Token: 0x04000A99 RID: 2713
		public const short Fill__RECTTOP = 402;

		// Token: 0x04000A9A RID: 2714
		public const short Fill__RECTRIGHT = 403;

		// Token: 0x04000A9B RID: 2715
		public const short Fill__RECTBOTTOM = 404;

		// Token: 0x04000A9C RID: 2716
		public const short Fill__DZTYPE = 405;

		// Token: 0x04000A9D RID: 2717
		public const short Fill__SHADEPRESet = 406;

		// Token: 0x04000A9E RID: 2718
		public const short Fill__SHADECOLORS = 407;

		// Token: 0x04000A9F RID: 2719
		public const short Fill__ORIGINX = 408;

		// Token: 0x04000AA0 RID: 2720
		public const short Fill__ORIGINY = 409;

		// Token: 0x04000AA1 RID: 2721
		public const short Fill__SHAPEORIGINX = 410;

		// Token: 0x04000AA2 RID: 2722
		public const short Fill__SHAPEORIGINY = 411;

		// Token: 0x04000AA3 RID: 2723
		public const short Fill__SHADETYPE = 412;

		// Token: 0x04000AA4 RID: 2724
		public const short Fill__FillED = 443;

		// Token: 0x04000AA5 RID: 2725
		public const short Fill__HITTESTFill = 444;

		// Token: 0x04000AA6 RID: 2726
		public const short Fill__SHAPE = 445;

		// Token: 0x04000AA7 RID: 2727
		public const short Fill__USERECT = 446;

		// Token: 0x04000AA8 RID: 2728
		public const short Fill__NOFillHITTEST = 447;

		// Token: 0x04000AA9 RID: 2729
		public const short LINESTYLE__COLOR = 448;

		// Token: 0x04000AAA RID: 2730
		public const short LINESTYLE__OPACITY = 449;

		// Token: 0x04000AAB RID: 2731
		public const short LINESTYLE__BACKCOLOR = 450;

		// Token: 0x04000AAC RID: 2732
		public const short LINESTYLE__CRMOD = 451;

		// Token: 0x04000AAD RID: 2733
		public const short LINESTYLE__LINETYPE = 452;

		// Token: 0x04000AAE RID: 2734
		public const short LINESTYLE__FillBLIP = 453;

		// Token: 0x04000AAF RID: 2735
		public const short LINESTYLE__FillBLIPNAME = 454;

		// Token: 0x04000AB0 RID: 2736
		public const short LINESTYLE__FillBLIPFLAGS = 455;

		// Token: 0x04000AB1 RID: 2737
		public const short LINESTYLE__FillWIDTH = 456;

		// Token: 0x04000AB2 RID: 2738
		public const short LINESTYLE__FillHEIGHT = 457;

		// Token: 0x04000AB3 RID: 2739
		public const short LINESTYLE__FillDZTYPE = 458;

		// Token: 0x04000AB4 RID: 2740
		public const short LINESTYLE__LINEWIDTH = 459;

		// Token: 0x04000AB5 RID: 2741
		public const short LINESTYLE__LINEMITERLIMIT = 460;

		// Token: 0x04000AB6 RID: 2742
		public const short LINESTYLE__LINESTYLE = 461;

		// Token: 0x04000AB7 RID: 2743
		public const short LINESTYLE__LINEDASHING = 462;

		// Token: 0x04000AB8 RID: 2744
		public const short LINESTYLE__LINEDASHSTYLE = 463;

		// Token: 0x04000AB9 RID: 2745
		public const short LINESTYLE__LINESTARTARROWHEAD = 464;

		// Token: 0x04000ABA RID: 2746
		public const short LINESTYLE__LINEENDARROWHEAD = 465;

		// Token: 0x04000ABB RID: 2747
		public const short LINESTYLE__LINESTARTARROWWIDTH = 466;

		// Token: 0x04000ABC RID: 2748
		public const short LINESTYLE__LINEESTARTARROWLength = 467;

		// Token: 0x04000ABD RID: 2749
		public const short LINESTYLE__LINEENDARROWWIDTH = 468;

		// Token: 0x04000ABE RID: 2750
		public const short LINESTYLE__LINEENDARROWLength = 469;

		// Token: 0x04000ABF RID: 2751
		public const short LINESTYLE__LINEJOINSTYLE = 470;

		// Token: 0x04000AC0 RID: 2752
		public const short LINESTYLE__LINEENDCAPSTYLE = 471;

		// Token: 0x04000AC1 RID: 2753
		public const short LINESTYLE__ARROWHEADSOK = 507;

		// Token: 0x04000AC2 RID: 2754
		public const short LINESTYLE__ANYLINE = 508;

		// Token: 0x04000AC3 RID: 2755
		public const short LINESTYLE__HITLINETEST = 509;

		// Token: 0x04000AC4 RID: 2756
		public const short LINESTYLE__LINEFillSHAPE = 510;

		// Token: 0x04000AC5 RID: 2757
		public const short LINESTYLE__NOLINEDRAWDASH = 511;

		// Token: 0x04000AC6 RID: 2758
		public const short SHADOWSTYLE__TYPE = 512;

		// Token: 0x04000AC7 RID: 2759
		public const short SHADOWSTYLE__COLOR = 513;

		// Token: 0x04000AC8 RID: 2760
		public const short SHADOWSTYLE__HIGHLIGHT = 514;

		// Token: 0x04000AC9 RID: 2761
		public const short SHADOWSTYLE__CRMOD = 515;

		// Token: 0x04000ACA RID: 2762
		public const short SHADOWSTYLE__OPACITY = 516;

		// Token: 0x04000ACB RID: 2763
		public const short SHADOWSTYLE__OFFSetX = 517;

		// Token: 0x04000ACC RID: 2764
		public const short SHADOWSTYLE__OFFSetY = 518;

		// Token: 0x04000ACD RID: 2765
		public const short SHADOWSTYLE__SECONDOFFSetX = 519;

		// Token: 0x04000ACE RID: 2766
		public const short SHADOWSTYLE__SECONDOFFSetY = 520;

		// Token: 0x04000ACF RID: 2767
		public const short SHADOWSTYLE__SCALEXTOX = 521;

		// Token: 0x04000AD0 RID: 2768
		public const short SHADOWSTYLE__SCALEYTOX = 522;

		// Token: 0x04000AD1 RID: 2769
		public const short SHADOWSTYLE__SCALEXTOY = 523;

		// Token: 0x04000AD2 RID: 2770
		public const short SHADOWSTYLE__SCALEYTOY = 524;

		// Token: 0x04000AD3 RID: 2771
		public const short SHADOWSTYLE__PERSPECTIVEX = 525;

		// Token: 0x04000AD4 RID: 2772
		public const short SHADOWSTYLE__PERSPECTIVEY = 526;

		// Token: 0x04000AD5 RID: 2773
		public const short SHADOWSTYLE__WEIGHT = 527;

		// Token: 0x04000AD6 RID: 2774
		public const short SHADOWSTYLE__ORIGINX = 528;

		// Token: 0x04000AD7 RID: 2775
		public const short SHADOWSTYLE__ORIGINY = 529;

		// Token: 0x04000AD8 RID: 2776
		public const short SHADOWSTYLE__SHADOW = 574;

		// Token: 0x04000AD9 RID: 2777
		public const short SHADOWSTYLE__SHADOWOBSURED = 575;

		// Token: 0x04000ADA RID: 2778
		public const short PERSPECTIVE__TYPE = 576;

		// Token: 0x04000ADB RID: 2779
		public const short PERSPECTIVE__OFFSetX = 577;

		// Token: 0x04000ADC RID: 2780
		public const short PERSPECTIVE__OFFSetY = 578;

		// Token: 0x04000ADD RID: 2781
		public const short PERSPECTIVE__SCALEXTOX = 579;

		// Token: 0x04000ADE RID: 2782
		public const short PERSPECTIVE__SCALEYTOX = 580;

		// Token: 0x04000ADF RID: 2783
		public const short PERSPECTIVE__SCALEXTOY = 581;

		// Token: 0x04000AE0 RID: 2784
		public const short PERSPECTIVE__SCALEYTOY = 582;

		// Token: 0x04000AE1 RID: 2785
		public const short PERSPECTIVE__PERSPECTIVEX = 583;

		// Token: 0x04000AE2 RID: 2786
		public const short PERSPECTIVE__PERSPECTIVEY = 584;

		// Token: 0x04000AE3 RID: 2787
		public const short PERSPECTIVE__WEIGHT = 585;

		// Token: 0x04000AE4 RID: 2788
		public const short PERSPECTIVE__ORIGINX = 586;

		// Token: 0x04000AE5 RID: 2789
		public const short PERSPECTIVE__ORIGINY = 587;

		// Token: 0x04000AE6 RID: 2790
		public const short PERSPECTIVE__PERSPECTIVEON = 639;

		// Token: 0x04000AE7 RID: 2791
		public const short THREED__SPECULARAMOUNT = 640;

		// Token: 0x04000AE8 RID: 2792
		public const short THREED__DIFFUSEAMOUNT = 661;

		// Token: 0x04000AE9 RID: 2793
		public const short THREED__SHININESS = 662;

		// Token: 0x04000AEA RID: 2794
		public const short THREED__EDGetHICKNESS = 663;

		// Token: 0x04000AEB RID: 2795
		public const short THREED__EXTRUDEFORWARD = 664;

		// Token: 0x04000AEC RID: 2796
		public const short THREED__EXTRUDEBACKWARD = 665;

		// Token: 0x04000AED RID: 2797
		public const short THREED__EXTRUDEPLANE = 666;

		// Token: 0x04000AEE RID: 2798
		public const short THREED__EXTRUSIONCOLOR = 667;

		// Token: 0x04000AEF RID: 2799
		public const short THREED__CRMOD = 648;

		// Token: 0x04000AF0 RID: 2800
		public const short THREED__3DEFFECT = 700;

		// Token: 0x04000AF1 RID: 2801
		public const short THREED__METALLIC = 701;

		// Token: 0x04000AF2 RID: 2802
		public const short THREED__USEEXTRUSIONCOLOR = 702;

		// Token: 0x04000AF3 RID: 2803
		public const short THREED__LIGHTFACE = 703;

		// Token: 0x04000AF4 RID: 2804
		public const short THREEDSTYLE__YROTATIONANGLE = 704;

		// Token: 0x04000AF5 RID: 2805
		public const short THREEDSTYLE__XROTATIONANGLE = 705;

		// Token: 0x04000AF6 RID: 2806
		public const short THREEDSTYLE__ROTATIONAXISX = 706;

		// Token: 0x04000AF7 RID: 2807
		public const short THREEDSTYLE__ROTATIONAXISY = 707;

		// Token: 0x04000AF8 RID: 2808
		public const short THREEDSTYLE__ROTATIONAXISZ = 708;

		// Token: 0x04000AF9 RID: 2809
		public const short THREEDSTYLE__ROTATIONANGLE = 709;

		// Token: 0x04000AFA RID: 2810
		public const short THREEDSTYLE__ROTATIONCENTERX = 710;

		// Token: 0x04000AFB RID: 2811
		public const short THREEDSTYLE__ROTATIONCENTERY = 711;

		// Token: 0x04000AFC RID: 2812
		public const short THREEDSTYLE__ROTATIONCENTERZ = 712;

		// Token: 0x04000AFD RID: 2813
		public const short THREEDSTYLE__RENDERMODE = 713;

		// Token: 0x04000AFE RID: 2814
		public const short THREEDSTYLE__TOLERANCE = 714;

		// Token: 0x04000AFF RID: 2815
		public const short THREEDSTYLE__XVIEWPOINT = 715;

		// Token: 0x04000B00 RID: 2816
		public const short THREEDSTYLE__YVIEWPOINT = 716;

		// Token: 0x04000B01 RID: 2817
		public const short THREEDSTYLE__ZVIEWPOINT = 717;

		// Token: 0x04000B02 RID: 2818
		public const short THREEDSTYLE__ORIGINX = 718;

		// Token: 0x04000B03 RID: 2819
		public const short THREEDSTYLE__ORIGINY = 719;

		// Token: 0x04000B04 RID: 2820
		public const short THREEDSTYLE__SKEWANGLE = 720;

		// Token: 0x04000B05 RID: 2821
		public const short THREEDSTYLE__SKEWAMOUNT = 721;

		// Token: 0x04000B06 RID: 2822
		public const short THREEDSTYLE__AMBIENTINTENSITY = 722;

		// Token: 0x04000B07 RID: 2823
		public const short THREEDSTYLE__KEYX = 723;

		// Token: 0x04000B08 RID: 2824
		public const short THREEDSTYLE__KEYY = 724;

		// Token: 0x04000B09 RID: 2825
		public const short THREEDSTYLE__KEYZ = 725;

		// Token: 0x04000B0A RID: 2826
		public const short THREEDSTYLE__KEYINTENSITY = 726;

		// Token: 0x04000B0B RID: 2827
		public const short THREEDSTYLE__FillX = 727;

		// Token: 0x04000B0C RID: 2828
		public const short THREEDSTYLE__FillY = 728;

		// Token: 0x04000B0D RID: 2829
		public const short THREEDSTYLE__FillZ = 729;

		// Token: 0x04000B0E RID: 2830
		public const short THREEDSTYLE__FillINTENSITY = 730;

		// Token: 0x04000B0F RID: 2831
		public const short THREEDSTYLE__CONSTRAINROTATION = 763;

		// Token: 0x04000B10 RID: 2832
		public const short THREEDSTYLE__ROTATIONCENTERAUTO = 764;

		// Token: 0x04000B11 RID: 2833
		public const short THREEDSTYLE__PARALLEL = 765;

		// Token: 0x04000B12 RID: 2834
		public const short THREEDSTYLE__KEYHARSH = 766;

		// Token: 0x04000B13 RID: 2835
		public const short THREEDSTYLE__FillHARSH = 767;

		// Token: 0x04000B14 RID: 2836
		public const short SHAPE__MASTER = 769;

		// Token: 0x04000B15 RID: 2837
		public const short SHAPE__CONNECTORSTYLE = 771;

		// Token: 0x04000B16 RID: 2838
		public const short SHAPE__BLACKANDWHITESetTINGS = 772;

		// Token: 0x04000B17 RID: 2839
		public const short SHAPE__WMODEPUREBW = 773;

		// Token: 0x04000B18 RID: 2840
		public const short SHAPE__WMODEBW = 774;

		// Token: 0x04000B19 RID: 2841
		public const short SHAPE__OLEICON = 826;

		// Token: 0x04000B1A RID: 2842
		public const short SHAPE__PREFERRELATIVERESIZE = 827;

		// Token: 0x04000B1B RID: 2843
		public const short SHAPE__LOCKSHAPETYPE = 828;

		// Token: 0x04000B1C RID: 2844
		public const short SHAPE__DELETEATTACHEDOBJECT = 830;

		// Token: 0x04000B1D RID: 2845
		public const short SHAPE__BACKGROUNDSHAPE = 831;

		// Token: 0x04000B1E RID: 2846
		public const short CALLOUT__CALLOUTTYPE = 832;

		// Token: 0x04000B1F RID: 2847
		public const short CALLOUT__XYCALLOUTGAP = 833;

		// Token: 0x04000B20 RID: 2848
		public const short CALLOUT__CALLOUTANGLE = 834;

		// Token: 0x04000B21 RID: 2849
		public const short CALLOUT__CALLOUTDROPTYPE = 835;

		// Token: 0x04000B22 RID: 2850
		public const short CALLOUT__CALLOUTDROPSPECIFIED = 836;

		// Token: 0x04000B23 RID: 2851
		public const short CALLOUT__CALLOUTLengthSPECIFIED = 837;

		// Token: 0x04000B24 RID: 2852
		public const short CALLOUT__ISCALLOUT = 889;

		// Token: 0x04000B25 RID: 2853
		public const short CALLOUT__CALLOUTACCENTBAR = 890;

		// Token: 0x04000B26 RID: 2854
		public const short CALLOUT__CALLOUTTEXTBORDER = 891;

		// Token: 0x04000B27 RID: 2855
		public const short CALLOUT__CALLOUTMINUSX = 892;

		// Token: 0x04000B28 RID: 2856
		public const short CALLOUT__CALLOUTMINUSY = 893;

		// Token: 0x04000B29 RID: 2857
		public const short CALLOUT__DROPAUTO = 894;

		// Token: 0x04000B2A RID: 2858
		public const short CALLOUT__LengthSPECIFIED = 895;

		// Token: 0x04000B2B RID: 2859
		public const short GROUPSHAPE__SHAPENAME = 896;

		// Token: 0x04000B2C RID: 2860
		public const short GROUPSHAPE__DESCRIPTION = 897;

		// Token: 0x04000B2D RID: 2861
		public const short GROUPSHAPE__HYPERLINK = 898;

		// Token: 0x04000B2E RID: 2862
		public const short GROUPSHAPE__WRAPPOLYGONVERTICES = 899;

		// Token: 0x04000B2F RID: 2863
		public const short GROUPSHAPE__WRAPDISTLEFT = 900;

		// Token: 0x04000B30 RID: 2864
		public const short GROUPSHAPE__WRAPDISTTOP = 901;

		// Token: 0x04000B31 RID: 2865
		public const short GROUPSHAPE__WRAPDISTRIGHT = 902;

		// Token: 0x04000B32 RID: 2866
		public const short GROUPSHAPE__WRAPDISTBOTTOM = 903;

		// Token: 0x04000B33 RID: 2867
		public const short GROUPSHAPE__REGROUPID = 904;

		// Token: 0x04000B34 RID: 2868
		public const short GROUPSHAPE__EDITEDWRAP = 953;

		// Token: 0x04000B35 RID: 2869
		public const short GROUPSHAPE__BEHINDDOCUMENT = 954;

		// Token: 0x04000B36 RID: 2870
		public const short GROUPSHAPE__ONDBLCLICKNOTIFY = 955;

		// Token: 0x04000B37 RID: 2871
		public const short GROUPSHAPE__ISBUTTON = 956;

		// Token: 0x04000B38 RID: 2872
		public const short GROUPSHAPE__1DADJUSTMENT = 957;

		// Token: 0x04000B39 RID: 2873
		public const short GROUPSHAPE__HIDDEN = 958;

		// Token: 0x04000B3A RID: 2874
		public const short GROUPSHAPE__PRINT = 959;

		// Token: 0x04000B3B RID: 2875
		private static Hashtable properties;
	}
}
