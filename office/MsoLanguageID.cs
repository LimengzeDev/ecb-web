using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000089 RID: 137
	public enum MsoLanguageID
	{
		// Token: 0x0400044C RID: 1100
		msoLanguageIDMixed = -2,
		// Token: 0x0400044D RID: 1101
		msoLanguageIDNone = 0,
		// Token: 0x0400044E RID: 1102
		msoLanguageIDNoProofing = 1024,
		// Token: 0x0400044F RID: 1103
		msoLanguageIDAfrikaans = 1078,
		// Token: 0x04000450 RID: 1104
		msoLanguageIDAlbanian = 1052,
		// Token: 0x04000451 RID: 1105
		msoLanguageIDAmharic = 1118,
		// Token: 0x04000452 RID: 1106
		msoLanguageIDArabicAlgeria = 5121,
		// Token: 0x04000453 RID: 1107
		msoLanguageIDArabicBahrain = 15361,
		// Token: 0x04000454 RID: 1108
		msoLanguageIDArabicEgypt = 3073,
		// Token: 0x04000455 RID: 1109
		msoLanguageIDArabicIraq = 2049,
		// Token: 0x04000456 RID: 1110
		msoLanguageIDArabicJordan = 11265,
		// Token: 0x04000457 RID: 1111
		msoLanguageIDArabicKuwait = 13313,
		// Token: 0x04000458 RID: 1112
		msoLanguageIDArabicLebanon = 12289,
		// Token: 0x04000459 RID: 1113
		msoLanguageIDArabicLibya = 4097,
		// Token: 0x0400045A RID: 1114
		msoLanguageIDArabicMorocco = 6145,
		// Token: 0x0400045B RID: 1115
		msoLanguageIDArabicOman = 8193,
		// Token: 0x0400045C RID: 1116
		msoLanguageIDArabicQatar = 16385,
		// Token: 0x0400045D RID: 1117
		msoLanguageIDArabic = 1025,
		// Token: 0x0400045E RID: 1118
		msoLanguageIDArabicSyria = 10241,
		// Token: 0x0400045F RID: 1119
		msoLanguageIDArabicTunisia = 7169,
		// Token: 0x04000460 RID: 1120
		msoLanguageIDArabicUAE = 14337,
		// Token: 0x04000461 RID: 1121
		msoLanguageIDArabicYemen = 9217,
		// Token: 0x04000462 RID: 1122
		msoLanguageIDArmenian = 1067,
		// Token: 0x04000463 RID: 1123
		msoLanguageIDAssamese = 1101,
		// Token: 0x04000464 RID: 1124
		msoLanguageIDAzeriCyrillic = 2092,
		// Token: 0x04000465 RID: 1125
		msoLanguageIDAzeriLatin = 1068,
		// Token: 0x04000466 RID: 1126
		msoLanguageIDBasque,
		// Token: 0x04000467 RID: 1127
		msoLanguageIDByelorussian = 1059,
		// Token: 0x04000468 RID: 1128
		msoLanguageIDBengali = 1093,
		// Token: 0x04000469 RID: 1129
		msoLanguageIDBosnian = 4122,
		// Token: 0x0400046A RID: 1130
		msoLanguageIDBosnianBosniaHerzegovinaCyrillic = 8218,
		// Token: 0x0400046B RID: 1131
		msoLanguageIDBosnianBosniaHerzegovinaLatin = 5146,
		// Token: 0x0400046C RID: 1132
		msoLanguageIDBulgarian = 1026,
		// Token: 0x0400046D RID: 1133
		msoLanguageIDBurmese = 1109,
		// Token: 0x0400046E RID: 1134
		msoLanguageIDCatalan = 1027,
		// Token: 0x0400046F RID: 1135
		msoLanguageIDChineseHongKongSAR = 3076,
		// Token: 0x04000470 RID: 1136
		msoLanguageIDChineseMacaoSAR = 5124,
		// Token: 0x04000471 RID: 1137
		msoLanguageIDSimplifiedChinese = 2052,
		// Token: 0x04000472 RID: 1138
		msoLanguageIDChineseSingapore = 4100,
		// Token: 0x04000473 RID: 1139
		msoLanguageIDTraditionalChinese = 1028,
		// Token: 0x04000474 RID: 1140
		msoLanguageIDCherokee = 1116,
		// Token: 0x04000475 RID: 1141
		msoLanguageIDCroatian = 1050,
		// Token: 0x04000476 RID: 1142
		msoLanguageIDCzech = 1029,
		// Token: 0x04000477 RID: 1143
		msoLanguageIDDanish,
		// Token: 0x04000478 RID: 1144
		msoLanguageIDDivehi = 1125,
		// Token: 0x04000479 RID: 1145
		msoLanguageIDBelgianDutch = 2067,
		// Token: 0x0400047A RID: 1146
		msoLanguageIDDutch = 1043,
		// Token: 0x0400047B RID: 1147
		[TypeLibVar(64)]
		msoLanguageIDDzongkhaBhutan = 2129,
		// Token: 0x0400047C RID: 1148
		msoLanguageIDEdo = 1126,
		// Token: 0x0400047D RID: 1149
		msoLanguageIDEnglishAUS = 3081,
		// Token: 0x0400047E RID: 1150
		msoLanguageIDEnglishBelize = 10249,
		// Token: 0x0400047F RID: 1151
		msoLanguageIDEnglishCanadian = 4105,
		// Token: 0x04000480 RID: 1152
		msoLanguageIDEnglishCaribbean = 9225,
		// Token: 0x04000481 RID: 1153
		msoLanguageIDEnglishIndonesia = 14345,
		// Token: 0x04000482 RID: 1154
		msoLanguageIDEnglishIreland = 6153,
		// Token: 0x04000483 RID: 1155
		msoLanguageIDEnglishJamaica = 8201,
		// Token: 0x04000484 RID: 1156
		msoLanguageIDEnglishNewZealand = 5129,
		// Token: 0x04000485 RID: 1157
		msoLanguageIDEnglishPhilippines = 13321,
		// Token: 0x04000486 RID: 1158
		msoLanguageIDEnglishSouthAfrica = 7177,
		// Token: 0x04000487 RID: 1159
		msoLanguageIDEnglishTrinidadTobago = 11273,
		// Token: 0x04000488 RID: 1160
		msoLanguageIDEnglishUK = 2057,
		// Token: 0x04000489 RID: 1161
		msoLanguageIDEnglishUS = 1033,
		// Token: 0x0400048A RID: 1162
		msoLanguageIDEnglishZimbabwe = 12297,
		// Token: 0x0400048B RID: 1163
		msoLanguageIDEstonian = 1061,
		// Token: 0x0400048C RID: 1164
		msoLanguageIDFaeroese = 1080,
		// Token: 0x0400048D RID: 1165
		msoLanguageIDFarsi = 1065,
		// Token: 0x0400048E RID: 1166
		msoLanguageIDFilipino = 1124,
		// Token: 0x0400048F RID: 1167
		msoLanguageIDFinnish = 1035,
		// Token: 0x04000490 RID: 1168
		msoLanguageIDBelgianFrench = 2060,
		// Token: 0x04000491 RID: 1169
		msoLanguageIDFrenchCameroon = 11276,
		// Token: 0x04000492 RID: 1170
		msoLanguageIDFrenchCanadian = 3084,
		// Token: 0x04000493 RID: 1171
		msoLanguageIDFrenchCotedIvoire = 12300,
		// Token: 0x04000494 RID: 1172
		msoLanguageIDFrench = 1036,
		// Token: 0x04000495 RID: 1173
		msoLanguageIDFrenchHaiti = 15372,
		// Token: 0x04000496 RID: 1174
		msoLanguageIDFrenchLuxembourg = 5132,
		// Token: 0x04000497 RID: 1175
		msoLanguageIDFrenchMali = 13324,
		// Token: 0x04000498 RID: 1176
		msoLanguageIDFrenchMonaco = 6156,
		// Token: 0x04000499 RID: 1177
		msoLanguageIDFrenchMorocco = 14348,
		// Token: 0x0400049A RID: 1178
		msoLanguageIDFrenchReunion = 8204,
		// Token: 0x0400049B RID: 1179
		msoLanguageIDFrenchSenegal = 10252,
		// Token: 0x0400049C RID: 1180
		msoLanguageIDSwissFrench = 4108,
		// Token: 0x0400049D RID: 1181
		msoLanguageIDFrenchWestIndies = 7180,
		// Token: 0x0400049E RID: 1182
		[TypeLibVar(64)]
		msoLanguageIDFrenchZaire = 9228,
		// Token: 0x0400049F RID: 1183
		msoLanguageIDFrenchCongoDRC = 9228,
		// Token: 0x040004A0 RID: 1184
		msoLanguageIDFrisianNetherlands = 1122,
		// Token: 0x040004A1 RID: 1185
		msoLanguageIDFulfulde = 1127,
		// Token: 0x040004A2 RID: 1186
		msoLanguageIDGaelicIreland = 2108,
		// Token: 0x040004A3 RID: 1187
		msoLanguageIDGaelicScotland = 1084,
		// Token: 0x040004A4 RID: 1188
		msoLanguageIDGalician = 1110,
		// Token: 0x040004A5 RID: 1189
		msoLanguageIDGeorgian = 1079,
		// Token: 0x040004A6 RID: 1190
		msoLanguageIDGermanAustria = 3079,
		// Token: 0x040004A7 RID: 1191
		msoLanguageIDGerman = 1031,
		// Token: 0x040004A8 RID: 1192
		msoLanguageIDGermanLiechtenstein = 5127,
		// Token: 0x040004A9 RID: 1193
		msoLanguageIDGermanLuxembourg = 4103,
		// Token: 0x040004AA RID: 1194
		msoLanguageIDSwissGerman = 2055,
		// Token: 0x040004AB RID: 1195
		msoLanguageIDGreek = 1032,
		// Token: 0x040004AC RID: 1196
		msoLanguageIDGuarani = 1140,
		// Token: 0x040004AD RID: 1197
		msoLanguageIDGujarati = 1095,
		// Token: 0x040004AE RID: 1198
		msoLanguageIDHausa = 1128,
		// Token: 0x040004AF RID: 1199
		msoLanguageIDHawaiian = 1141,
		// Token: 0x040004B0 RID: 1200
		msoLanguageIDHebrew = 1037,
		// Token: 0x040004B1 RID: 1201
		msoLanguageIDHindi = 1081,
		// Token: 0x040004B2 RID: 1202
		msoLanguageIDHungarian = 1038,
		// Token: 0x040004B3 RID: 1203
		msoLanguageIDIbibio = 1129,
		// Token: 0x040004B4 RID: 1204
		msoLanguageIDIcelandic = 1039,
		// Token: 0x040004B5 RID: 1205
		msoLanguageIDIgbo = 1136,
		// Token: 0x040004B6 RID: 1206
		msoLanguageIDIndonesian = 1057,
		// Token: 0x040004B7 RID: 1207
		msoLanguageIDInuktitut = 1117,
		// Token: 0x040004B8 RID: 1208
		msoLanguageIDItalian = 1040,
		// Token: 0x040004B9 RID: 1209
		msoLanguageIDSwissItalian = 2064,
		// Token: 0x040004BA RID: 1210
		msoLanguageIDJapanese = 1041,
		// Token: 0x040004BB RID: 1211
		msoLanguageIDKannada = 1099,
		// Token: 0x040004BC RID: 1212
		msoLanguageIDKanuri = 1137,
		// Token: 0x040004BD RID: 1213
		msoLanguageIDKashmiri = 1120,
		// Token: 0x040004BE RID: 1214
		msoLanguageIDKashmiriDevanagari = 2144,
		// Token: 0x040004BF RID: 1215
		msoLanguageIDKazakh = 1087,
		// Token: 0x040004C0 RID: 1216
		msoLanguageIDKhmer = 1107,
		// Token: 0x040004C1 RID: 1217
		msoLanguageIDKirghiz = 1088,
		// Token: 0x040004C2 RID: 1218
		msoLanguageIDKonkani = 1111,
		// Token: 0x040004C3 RID: 1219
		msoLanguageIDKorean = 1042,
		// Token: 0x040004C4 RID: 1220
		msoLanguageIDKyrgyz = 1088,
		// Token: 0x040004C5 RID: 1221
		msoLanguageIDLatin = 1142,
		// Token: 0x040004C6 RID: 1222
		msoLanguageIDLao = 1108,
		// Token: 0x040004C7 RID: 1223
		msoLanguageIDLatvian = 1062,
		// Token: 0x040004C8 RID: 1224
		msoLanguageIDLithuanian,
		// Token: 0x040004C9 RID: 1225
		[TypeLibVar(64)]
		msoLanguageIDMacedonian = 1071,
		// Token: 0x040004CA RID: 1226
		msoLanguageIDMacedonianFYROM = 1071,
		// Token: 0x040004CB RID: 1227
		msoLanguageIDMalaysian = 1086,
		// Token: 0x040004CC RID: 1228
		msoLanguageIDMalayBruneiDarussalam = 2110,
		// Token: 0x040004CD RID: 1229
		msoLanguageIDMalayalam = 1100,
		// Token: 0x040004CE RID: 1230
		msoLanguageIDMaltese = 1082,
		// Token: 0x040004CF RID: 1231
		msoLanguageIDManipuri = 1112,
		// Token: 0x040004D0 RID: 1232
		msoLanguageIDMaori = 1153,
		// Token: 0x040004D1 RID: 1233
		msoLanguageIDMarathi = 1102,
		// Token: 0x040004D2 RID: 1234
		msoLanguageIDMongolian = 1104,
		// Token: 0x040004D3 RID: 1235
		msoLanguageIDNepali = 1121,
		// Token: 0x040004D4 RID: 1236
		msoLanguageIDNorwegianBokmol = 1044,
		// Token: 0x040004D5 RID: 1237
		msoLanguageIDNorwegianNynorsk = 2068,
		// Token: 0x040004D6 RID: 1238
		msoLanguageIDOriya = 1096,
		// Token: 0x040004D7 RID: 1239
		msoLanguageIDOromo = 1138,
		// Token: 0x040004D8 RID: 1240
		msoLanguageIDPashto = 1123,
		// Token: 0x040004D9 RID: 1241
		msoLanguageIDPolish = 1045,
		// Token: 0x040004DA RID: 1242
		msoLanguageIDBrazilianPortuguese,
		// Token: 0x040004DB RID: 1243
		msoLanguageIDPortuguese = 2070,
		// Token: 0x040004DC RID: 1244
		msoLanguageIDPunjabi = 1094,
		// Token: 0x040004DD RID: 1245
		msoLanguageIDQuechuaBolivia = 1131,
		// Token: 0x040004DE RID: 1246
		msoLanguageIDQuechuaEcuador = 2155,
		// Token: 0x040004DF RID: 1247
		msoLanguageIDQuechuaPeru = 3179,
		// Token: 0x040004E0 RID: 1248
		msoLanguageIDRhaetoRomanic = 1047,
		// Token: 0x040004E1 RID: 1249
		msoLanguageIDRomanianMoldova = 2072,
		// Token: 0x040004E2 RID: 1250
		msoLanguageIDRomanian = 1048,
		// Token: 0x040004E3 RID: 1251
		msoLanguageIDRussianMoldova = 2073,
		// Token: 0x040004E4 RID: 1252
		msoLanguageIDRussian = 1049,
		// Token: 0x040004E5 RID: 1253
		msoLanguageIDSamiLappish = 1083,
		// Token: 0x040004E6 RID: 1254
		msoLanguageIDSanskrit = 1103,
		// Token: 0x040004E7 RID: 1255
		msoLanguageIDSepedi = 1132,
		// Token: 0x040004E8 RID: 1256
		msoLanguageIDSerbianBosniaHerzegovinaCyrillic = 7194,
		// Token: 0x040004E9 RID: 1257
		msoLanguageIDSerbianBosniaHerzegovinaLatin = 6170,
		// Token: 0x040004EA RID: 1258
		msoLanguageIDSerbianCyrillic = 3098,
		// Token: 0x040004EB RID: 1259
		msoLanguageIDSerbianLatin = 2074,
		// Token: 0x040004EC RID: 1260
		msoLanguageIDSesotho = 1072,
		// Token: 0x040004ED RID: 1261
		msoLanguageIDSindhi = 1113,
		// Token: 0x040004EE RID: 1262
		msoLanguageIDSindhiPakistan = 2137,
		// Token: 0x040004EF RID: 1263
		msoLanguageIDSinhalese = 1115,
		// Token: 0x040004F0 RID: 1264
		msoLanguageIDSlovak = 1051,
		// Token: 0x040004F1 RID: 1265
		msoLanguageIDSlovenian = 1060,
		// Token: 0x040004F2 RID: 1266
		msoLanguageIDSomali = 1143,
		// Token: 0x040004F3 RID: 1267
		msoLanguageIDSorbian = 1070,
		// Token: 0x040004F4 RID: 1268
		msoLanguageIDSpanishArgentina = 11274,
		// Token: 0x040004F5 RID: 1269
		msoLanguageIDSpanishBolivia = 16394,
		// Token: 0x040004F6 RID: 1270
		msoLanguageIDSpanishChile = 13322,
		// Token: 0x040004F7 RID: 1271
		msoLanguageIDSpanishColombia = 9226,
		// Token: 0x040004F8 RID: 1272
		msoLanguageIDSpanishCostaRica = 5130,
		// Token: 0x040004F9 RID: 1273
		msoLanguageIDSpanishDominicanRepublic = 7178,
		// Token: 0x040004FA RID: 1274
		msoLanguageIDSpanishEcuador = 12298,
		// Token: 0x040004FB RID: 1275
		msoLanguageIDSpanishElSalvador = 17418,
		// Token: 0x040004FC RID: 1276
		msoLanguageIDSpanishGuatemala = 4106,
		// Token: 0x040004FD RID: 1277
		msoLanguageIDSpanishHonduras = 18442,
		// Token: 0x040004FE RID: 1278
		msoLanguageIDMexicanSpanish = 2058,
		// Token: 0x040004FF RID: 1279
		msoLanguageIDSpanishNicaragua = 19466,
		// Token: 0x04000500 RID: 1280
		msoLanguageIDSpanishPanama = 6154,
		// Token: 0x04000501 RID: 1281
		msoLanguageIDSpanishParaguay = 15370,
		// Token: 0x04000502 RID: 1282
		msoLanguageIDSpanishPeru = 10250,
		// Token: 0x04000503 RID: 1283
		msoLanguageIDSpanishPuertoRico = 20490,
		// Token: 0x04000504 RID: 1284
		msoLanguageIDSpanishModernSort = 3082,
		// Token: 0x04000505 RID: 1285
		msoLanguageIDSpanish = 1034,
		// Token: 0x04000506 RID: 1286
		msoLanguageIDSpanishUruguay = 14346,
		// Token: 0x04000507 RID: 1287
		msoLanguageIDSpanishVenezuela = 8202,
		// Token: 0x04000508 RID: 1288
		msoLanguageIDSutu = 1072,
		// Token: 0x04000509 RID: 1289
		msoLanguageIDSwahili = 1089,
		// Token: 0x0400050A RID: 1290
		msoLanguageIDSwedishFinland = 2077,
		// Token: 0x0400050B RID: 1291
		msoLanguageIDSwedish = 1053,
		// Token: 0x0400050C RID: 1292
		msoLanguageIDSyriac = 1114,
		// Token: 0x0400050D RID: 1293
		msoLanguageIDTajik = 1064,
		// Token: 0x0400050E RID: 1294
		msoLanguageIDTamil = 1097,
		// Token: 0x0400050F RID: 1295
		msoLanguageIDTamazight = 1119,
		// Token: 0x04000510 RID: 1296
		msoLanguageIDTamazightLatin = 2143,
		// Token: 0x04000511 RID: 1297
		msoLanguageIDTatar = 1092,
		// Token: 0x04000512 RID: 1298
		msoLanguageIDTelugu = 1098,
		// Token: 0x04000513 RID: 1299
		msoLanguageIDThai = 1054,
		// Token: 0x04000514 RID: 1300
		msoLanguageIDTibetan = 1105,
		// Token: 0x04000515 RID: 1301
		msoLanguageIDTigrignaEthiopic = 1139,
		// Token: 0x04000516 RID: 1302
		msoLanguageIDTigrignaEritrea = 2163,
		// Token: 0x04000517 RID: 1303
		msoLanguageIDTsonga = 1073,
		// Token: 0x04000518 RID: 1304
		msoLanguageIDTswana,
		// Token: 0x04000519 RID: 1305
		msoLanguageIDTurkish = 1055,
		// Token: 0x0400051A RID: 1306
		msoLanguageIDTurkmen = 1090,
		// Token: 0x0400051B RID: 1307
		msoLanguageIDUkrainian = 1058,
		// Token: 0x0400051C RID: 1308
		msoLanguageIDUrdu = 1056,
		// Token: 0x0400051D RID: 1309
		msoLanguageIDUzbekCyrillic = 2115,
		// Token: 0x0400051E RID: 1310
		msoLanguageIDUzbekLatin = 1091,
		// Token: 0x0400051F RID: 1311
		msoLanguageIDVenda = 1075,
		// Token: 0x04000520 RID: 1312
		msoLanguageIDVietnamese = 1066,
		// Token: 0x04000521 RID: 1313
		msoLanguageIDWelsh = 1106,
		// Token: 0x04000522 RID: 1314
		msoLanguageIDXhosa = 1076,
		// Token: 0x04000523 RID: 1315
		msoLanguageIDYi = 1144,
		// Token: 0x04000524 RID: 1316
		msoLanguageIDYiddish = 1085,
		// Token: 0x04000525 RID: 1317
		msoLanguageIDYoruba = 1130,
		// Token: 0x04000526 RID: 1318
		msoLanguageIDZulu = 1077
	}
}
