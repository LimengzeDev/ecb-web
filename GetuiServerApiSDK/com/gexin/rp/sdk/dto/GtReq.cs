using System;
using System.Diagnostics;
using Google.ProtocolBuffers;
using Google.ProtocolBuffers.Descriptors;
using Google.ProtocolBuffers.FieldAccess;

namespace com.gexin.rp.sdk.dto
{
	// Token: 0x02000003 RID: 3
	[DebuggerNonUserCode]
	public static class GtReq
	{
		// Token: 0x0600000A RID: 10 RVA: 0x000020A2 File Offset: 0x000002A2
		public static void RegisterAllExtensions(ExtensionRegistry registry)
		{
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000B RID: 11 RVA: 0x000020A4 File Offset: 0x000002A4
		public static FileDescriptor Descriptor
		{
			get
			{
				return GtReq.descriptor;
			}
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000020AC File Offset: 0x000002AC
		static GtReq()
		{
			byte[] descriptorData = Convert.FromBase64String(string.Concat(new string[]
			{
				"CgtHdFJlcS5wcm90bxIUY29tLmdleGluLnJwLnNkay5kdG8iSAoGR3RBdXRo",
				"EgwKBHNpZ24YASACKAkSDgoGYXBwa2V5GAIgAigJEhEKCXRpbWVzdGFtcBgD",
				"IAIoAxINCgVzZXFJZBgEIAEoCSLrAQoMR3RBdXRoUmVzdWx0EgwKBGNvZGUY",
				"ASACKAUSFwoPcmVkaXJlY3RBZGRyZXNzGAIgASgJEg0KBXNlcUlkGAMgASgJ",
				"EgwKBGluZm8YBCABKAkSDQoFYXBwaWQYBSADKAkihwEKEEd0QXV0aFJlc3Vs",
				"dENvZGUSDQoJc3VjY2Vzc2VkEAASEQoNZmFpbGVkX25vU2lnbhABEhMKD2Zh",
				"aWxlZF9ub0FwcGtleRACEhYKEmZhaWxlZF9ub1RpbWVzdGFtcBADEhYKEmZh",
				"aWxlZF9BdXRoSWxsZWdhbBAEEgwKCHJlZGlyZWN0EAUiLwoLUmVxU2Vydkxp",
				"c3QSDQoFc2VxSWQYASABKAkSEQoJdGltZXN0YW1wGAMgAigDInwKEVJlcVNl",
				"cnZMaXN0UmVzdWx0EgwKBGNvZGUYASACKAUSDAoEaG9zdBgCIAMoCRINCgVz",
				"ZXFJZBgDIAEoCSI8ChVSZXFTZXJ2SG9zdFJlc3VsdENvZGUSDQoJc3VjY2Vz",
				"c2VkEAASCgoGZmFpbGVkEAESCAoEYnVzeRACIkMKDlB1c2hMaXN0UmVzdWx0",
				"EjEKB3Jlc3VsdHMYASADKAsyIC5jb20uZ2V4aW4ucnAuc2RrLmR0by5QdXNo",
				"UmVzdWx0ItcCCgpQdXNoUmVzdWx0EjwKBnJlc3VsdBgBIAIoDjIsLmNvbS5n",
				"ZXhpbi5ycC5zZGsuZHRvLlB1c2hSZXN1bHQuRVB1c2hSZXN1bHQSDgoGdGFz",
				"a0lkGAIgAigJEhEKCW1lc3NhZ2VJZBgDIAIoCRINCgVzZXFJZBgEIAIoCRIO",
				"CgZ0YXJnZXQYBSACKAkSDAoEaW5mbxgGIAEoCRIPCgd0cmFjZUlkGAcgASgJ",
				"IqkBCgtFUHVzaFJlc3VsdBIUChBzdWNjZXNzZWRfb25saW5lEAASFQoRc3Vj",
				"Y2Vzc2VkX29mZmxpbmUQARIUChBzdWNjZXNzZWRfaWdub3JlEAISCgoGZmFp",
				"bGVkEAMSCAoEYnVzeRAEEhYKEnN1Y2Nlc3Nfc3RhcnRCYXRjaBAFEhQKEHN1",
				"Y2Nlc3NfZW5kQmF0Y2gQBhITCg9zdWNjZXNzZWRfYXN5bmMQByKEAQoTUHVz",
				"aE9TU2luZ2xlTWVzc2FnZRINCgVzZXFJZBgBIAIoCRIwCgdtZXNzYWdlGAIg",
				"AigLMh8uY29tLmdleGluLnJwLnNkay5kdG8uT1NNZXNzYWdlEiwKBnRhcmdl",
				"dBgDIAIoCzIcLmNvbS5nZXhpbi5ycC5zZGsuZHRvLlRhcmdldCKZAQoUUHVz",
				"aE1NUFNpbmdsZU1lc3NhZ2USDQoFc2VxSWQYASACKAkSMQoHbWVzc2FnZRgC",
				"IAIoCzIgLmNvbS5nZXhpbi5ycC5zZGsuZHRvLk1NUE1lc3NhZ2USLAoGdGFy",
				"Z2V0GAMgAigLMhwuY29tLmdleGluLnJwLnNkay5kdG8uVGFyZ2V0EhEKCXJl",
				"cXVlc3RJZBgEIAEoCSKAAQoRU3RhcnRNTVBCYXRjaFRhc2sSMQoHbWVzc2Fn",
				"ZRgBIAIoCzIgLmNvbS5nZXhpbi5ycC5zZGsuZHRvLk1NUE1lc3NhZ2USEgoG",
				"ZXhwaXJlGAIgAigDOgI3MhINCgVzZXFJZBgDIAEoCRIVCg10YXNrR3JvdXBO",
				"YW1lGAQgASgJIlgKEFN0YXJ0T1NCYXRjaFRhc2sSMAoHbWVzc2FnZRgBIAIo",
				"CzIfLmNvbS5nZXhpbi5ycC5zZGsuZHRvLk9TTWVzc2FnZRISCgZleHBpcmUY",
				"AiACKAM6AjcyIl8KElNpbmdsZUJhdGNoUmVxdWVzdBIPCgdiYXRjaElkGAEg",
				"AigJEjgKCWJhdGNoSXRlbRgCIAMoCzIlLmNvbS5nZXhpbi5ycC5zZGsuZHRv",
				"LlNpbmdsZUJhdGNoSXRlbSIuCg9TaW5nbGVCYXRjaEl0ZW0SDQoFc2VxSWQY",
				"ASACKAUSDAoEZGF0YRgCIAIoCSJfCg9QdXNoTGlzdE1lc3NhZ2USDQoFc2Vx",
				"SWQYASACKAkSDgoGdGFza0lkGAIgAigJEi0KB3RhcmdldHMYAyADKAsyHC5j",
				"b20uZ2V4aW4ucnAuc2RrLmR0by5UYXJnZXQiLQoMRW5kQmF0Y2hUYXNrEg4K",
				"BnRhc2tJZBgBIAIoCRINCgVzZXFJZBgCIAEoCSJNCg1TdG9wQmF0Y2hUYXNr",
				"Eg4KBnRhc2tJZBgBIAIoCRIOCgZhcHBrZXkYAiACKAkSDQoFYXBwSWQYAyAB",
				"KAkSDQoFc2VxSWQYBCABKAkiQgoTU3RvcEJhdGNoVGFza1Jlc3VsdBIOCgZy",
				"ZXN1bHQYASACKAgSDAoEaW5mbxgCIAEoCRINCgVzZXFJZBgDIAEoCSKVAQoR",
				"UHVzaE1NUEFwcE1lc3NhZ2USMQoHbWVzc2FnZRgBIAIoCzIgLmNvbS5nZXhp",
				"bi5ycC5zZGsuZHRvLk1NUE1lc3NhZ2USEQoJYXBwSWRMaXN0GAIgAygJEhUK",
				"DXBob25lVHlwZUxpc3QYAyADKAkSFAoMcHJvdmluY2VMaXN0GAQgAygJEg0K",
				"BXNlcUlkGAUgASgJIrsBCgxTZXJ2ZXJOb3RpZnkSOwoEdHlwZRgBIAIoDjIt",
				"LmNvbS5nZXhpbi5ycC5zZGsuZHRvLlNlcnZlck5vdGlmeS5Ob3RpZnlUeXBl",
				"EgwKBGluZm8YAiABKAkSEQoJZXh0cmFkYXRhGAMgASgMEg0KBXNlcUlkGAQg",
				"ASgJIj4KCk5vdGlmeVR5cGUSCgoGbm9ybWFsEAASFQoRc2VydmVyTGlzdENo",
				"YW5nZWQQARINCglleGNlcHRpb24QAiIxChJTZXJ2ZXJOb3RpZnlSZXN1bHQS",
				"DQoFc2VxSWQYASACKAkSDAoEaW5mbxgCIAEoCSLAAQoJT1NNZXNzYWdlEhEK",
				"CWlzT2ZmbGluZRgCIAIoCBIcChFvZmZsaW5lRXhwaXJlVGltZRgDIAIoAzoB",
				"MRI2Cgt0cmFuc3BhcmVudBgEIAEoCzIhLmNvbS5nZXhpbi5ycC5zZGsuZHRv",
				"LlRyYW5zcGFyZW50EhEKCWV4dHJhRGF0YRgFIAEoCRIPCgdtc2dUeXBlGAYg",
				"ASgFEhQKDG1zZ1RyYWNlRmxhZxgHIAEoBRIQCghwcmlvcml0eRgIIAEoBSLp",
				"AQoKTU1QTWVzc2FnZRI2Cgt0cmFuc3BhcmVudBgCIAEoCzIhLmNvbS5nZXhp",
				"bi5ycC5zZGsuZHRvLlRyYW5zcGFyZW50EhEKCWV4dHJhRGF0YRgDIAEoCRIP",
				"Cgdtc2dUeXBlGAQgASgFEhQKDG1zZ1RyYWNlRmxhZxgFIAEoBRIYChBtc2dP",
				"ZmZsaW5lRXhwaXJlGAYgASgDEhcKCWlzT2ZmbGluZRgHIAEoCDoEdHJ1ZRIQ",
				"Cghwcmlvcml0eRgIIAEoBRIOCgZjZG5VcmwYCSABKAkSFAoGaXNTeW5jGAog",
				"ASgIOgR0cnVlIpECCgtUcmFuc3BhcmVudBIKCgJpZBgBIAIoCRIOCgZhY3Rp",
				"b24YAiACKAkSDgoGdGFza0lkGAMgAigJEg4KBmFwcEtleRgEIAIoCRINCgVh",
				"cHBJZBgFIAIoCRIRCgltZXNzYWdlSWQYBiACKAkSMAoIcHVzaEluZm8YByAB",
				"KAsyHi5jb20uZ2V4aW4ucnAuc2RrLmR0by5QdXNoSW5mbxI2CgthY3Rpb25D",
				"aGFpbhgIIAMoCzIhLmNvbS5nZXhpbi5ycC5zZGsuZHRvLkFjdGlvbkNoYWlu",
				"EhEKCWNvbmRpdGlvbhgJIAMoCRISCgp0ZW1wbGF0ZUlkGAogASgFEhMKC3Rh",
				"c2tHcm91cElkGAsgASgJItcCCghQdXNoSW5mbxIPCgdtZXNzYWdlGAEgASgJ",
				"EhEKCWFjdGlvbktleRgCIAEoCRINCgVzb3VuZBgDIAEoCRINCgViYWRnZRgE",
				"IAEoCRIPCgdwYXlsb2FkGAUgASgJEg4KBmxvY0tleRgGIAEoCRIPCgdsb2NB",
				"cmdzGAcgASgJEhQKDGFjdGlvbkxvY0tleRgIIAEoCRITCgtsYXVuY2hJbWFn",
				"ZRgJIAEoCRIYChBjb250ZW50QXZhaWxhYmxlGAogASgFEhIKCmludmFsaWRB",
				"UE4YCyABKAgSDwoHYXBuSnNvbhgMIAEoCRISCgppbnZhbGlkTVBOGA0gASgI",
				"Eg4KBm1wblhtbBgOIAEoCRITCgt2YWxpZE5vdGlmeRgPIAEoCBI0Cgpub3Rp",
				"ZnlJbmZvGBAgASgLMiAuY29tLmdleGluLnJwLnNkay5kdG8uTm90aWZ5SW5m",
				"byLGAQoKTm90aWZ5SW5mbxINCgV0aXRsZRgBIAIoCRIPCgdjb250ZW50GAIg",
				"AigJEg8KB3BheWxvYWQYAyABKAkSDgoGaW50ZW50GAQgASgJEgsKA3VybBgF",
				"IAEoCRI9CgR0eXBlGAYgASgOMiUuY29tLmdleGluLnJwLnNkay5kdG8uTm90",
				"aWZ5SW5mby5UeXBlOghfcGF5bG9hZCIrCgRUeXBlEgwKCF9wYXlsb2FkEAAS",
				"CwoHX2ludGVudBABEggKBF91cmwQAiKaCgoLQWN0aW9uQ2hhaW4SEAoIYWN0",
				"aW9uSWQYASACKAUSNAoEdHlwZRgCIAIoDjImLmNvbS5nZXhpbi5ycC5zZGsu",
				"ZHRvLkFjdGlvbkNoYWluLlR5cGUSDAoEbmV4dBgDIAEoBRIMCgRsb2dvGGQg",
				"ASgJEg8KB2xvZ29VUkwYZSABKAkSDQoFdGl0bGUYZiABKAkSDAoEdGV4dBhn",
				"IAEoCRIRCgljbGVhcmFibGUYaCABKAgSDAoEcmluZxhpIAEoCBIMCgRidXp6",
				"GGogASgIEhEKCWJhbm5lclVSTBhrIAEoCRILCgNpbWcYeCABKAkSLQoHYnV0",
				"dG9ucxh5IAMoCzIcLmNvbS5nZXhpbi5ycC5zZGsuZHRvLkJ1dHRvbhIOCgVh",
				"cHBpZBiMASABKAkSNwoMYXBwc3RhcnR1cGlkGI0BIAEoCzIgLmNvbS5nZXhp",
				"bi5ycC5zZGsuZHRvLkFwcFN0YXJ0VXASEgoJYXV0b3N0YXJ0GI4BIAEoCBIV",
				"CgxmYWlsZWRBY3Rpb24YjwEgASgFEgwKA3VybBigASABKAkSEAoHd2l0aGNp",
				"ZBihASABKAkSHgoOaXNfd2l0aG5ldHR5cGUYogEgASgIOgVmYWxzZRIQCgdh",
				"ZGRyZXNzGLQBIAEoCRIQCgdjb250ZW50GLUBIAEoCRILCgJjdBi2ASABKAMS",
				"LgoEZmxhZxi3ASABKA4yHy5jb20uZ2V4aW4ucnAuc2RrLmR0by5TTVNTdGF0",
				"dXMSGAoPc3VjY2Vzc2VkQWN0aW9uGMgBIAEoBRIaChF1bmluc3RhbGxlZEFj",
				"dGlvbhjJASABKAUSDQoEbmFtZRjcASABKAkSFAoLYXV0b0luc3RhbGwY3wEg",
				"ASgIEhkKEHdpZmlBdXRvZG93bmxvYWQY4QEgASgIEhYKDWZvcmNlRG93bmxv",
				"YWQY4gEgASgIEhUKDHNob3dQcm9ncmVzcxjjASABKAgSDQoEcG9zdBjxASAB",
				"KAkSEAoHaGVhZGVycxjyASABKAkSEgoJZ3JvdXBhYmxlGIQCIAEoCBIRCght",
				"bXNUaXRsZRiYAiABKAkSDwoGbW1zVVJMGJkCIAEoCRIQCgdwcmVsb2FkGKwC",
				"IAEoCBIPCgZ0YXNraWQYwAIgASgJEhEKCGR1cmF0aW9uGNQCIAEoAxINCgRk",
				"YXRlGOgCIAEoCRIOCgVzdHlwZRj8AiABKAkSMAoFZmllbGQY/QIgAygLMiAu",
				"Y29tLmdleGluLnJwLnNkay5kdG8uSW5uZXJGaWxlZCLgAgoEVHlwZRIICgRH",
				"b3RvEAASEAoMbm90aWZpY2F0aW9uEAESCQoFcG9wdXAQAhIMCghzdGFydGFw",
				"cBADEgwKCHN0YXJ0d2ViEAQSDAoIc21zaW5ib3gQBRIMCghjaGVja2FwcBAG",
				"EgcKA2VvYRAHEg8KC2FwcGRvd25sb2FkEAgSDAoIc3RhcnRzbXMQCRINCglo",
				"dHRwcHJveHkQChINCglzbXNpbmJveDIQCxINCgltbXNpbmJveDIQDBIMCghw",
				"b3B1cHdlYhANEggKBGRpYWwQDhIRCg1yZXBvcnRiaW5kYXBwEA8SFgoScmVw",
				"b3J0YWRkcGhvbmVpbmZvEBASEQoNcmVwb3J0YXBwbGlzdBAREhEKDXRlcm1p",
				"bmF0ZXRhc2sQEhINCglyZXBvcnRhcHAQExINCgllbmFibGVsb2cQFBIOCgpk",
				"aXNhYmxlbG9nEBUSDQoJdXBsb2FkbG9nEBYioQEKCklubmVyRmlsZWQSCwoD",
				"a2V5GAEgAigJEgsKA3ZhbBgCIAIoCRIzCgR0eXBlGAMgAigOMiUuY29tLmdl",
				"eGluLnJwLnNkay5kdG8uSW5uZXJGaWxlZC5UeXBlIkQKBFR5cGUSBwoDc3Ry",
				"EAASCQoFaW50MzIQARIJCgVpbnQ2NBACEggKBGZsb2EQAxIICgRkb3ViEAQS",
				"CQoFYm9vbGUQBSI6CgpBcHBTdGFydFVwEg8KB2FuZHJvaWQYASABKAkSDgoG",
				"c3ltYmlhGAIgASgJEgsKA2lvcxgDIAEoCSIkCgZCdXR0b24SDAoEdGV4dBgB",
				"IAEoCRIMCgRuZXh0GAIgASgFIjgKBlRhcmdldBINCgVhcHBJZBgBIAIoCRIQ",
				"CghjbGllbnRJZBgCIAIoCRINCgVhbGlhcxgDIAEoCSr1AgoFQ21kSUQSDQoJ",
				"R1RIRUFSREJUEAASCgoGR1RBVVRIEAESEQoNR1RBVVRIX1JFU1VMVBACEg8K",
				"C1JFUVNFUlZIT1NUEAMSFQoRUkVRU0VSVkhPU1RSRVNVTFQQBBIOCgpQVVNI",
				"UkVTVUxUEAUSFwoTUFVTSE9TU0lOR0xFTUVTU0FHRRAGEhgKFFBVU0hNTVBT",
				"SU5HTEVNRVNTQUdFEAcSFQoRU1RBUlRNTVBCQVRDSFRBU0sQCBIUChBTVEFS",
				"VE9TQkFUQ0hUQVNLEAkSEwoPUFVTSExJU1RNRVNTQUdFEAoSEAoMRU5EQkFU",
				"Q0hUQVNLEAsSFQoRUFVTSE1NUEFQUE1FU1NBR0UQDBIQCgxTRVJWRVJOT1RJ",
				"RlkQDRISCg5QVVNITElTVFJFU1VMVBAOEhYKElNFUlZFUk5PVElGWVJFU1VM",
				"VBAPEhEKDVNUT1BCQVRDSFRBU0sQEBIXChNTVE9QQkFUQ0hUQVNLUkVTVUxU",
				"EBEqIQoJU01TU3RhdHVzEgoKBnVucmVhZBAAEggKBHJlYWQQAUICSAE="
			}));
			FileDescriptor.InternalDescriptorAssigner descriptorAssigner = delegate(FileDescriptor root)
			{
				GtReq.descriptor = root;
				GtReq.internal__static_com_gexin_rp_sdk_dto_GtAuth__Descriptor = GtReq.Descriptor.MessageTypes[0];
				GtReq.internal__static_com_gexin_rp_sdk_dto_GtAuth__FieldAccessorTable = new FieldAccessorTable<GtAuth, GtAuth.Builder>(GtReq.internal__static_com_gexin_rp_sdk_dto_GtAuth__Descriptor, new string[]
				{
					"Sign",
					"Appkey",
					"Timestamp",
					"SeqId"
				});
				GtReq.internal__static_com_gexin_rp_sdk_dto_GtAuthResult__Descriptor = GtReq.Descriptor.MessageTypes[1];
				GtReq.internal__static_com_gexin_rp_sdk_dto_GtAuthResult__FieldAccessorTable = new FieldAccessorTable<GtAuthResult, GtAuthResult.Builder>(GtReq.internal__static_com_gexin_rp_sdk_dto_GtAuthResult__Descriptor, new string[]
				{
					"Code",
					"RedirectAddress",
					"SeqId",
					"Info",
					"Appid"
				});
				GtReq.internal__static_com_gexin_rp_sdk_dto_ReqServList__Descriptor = GtReq.Descriptor.MessageTypes[2];
				GtReq.internal__static_com_gexin_rp_sdk_dto_ReqServList__FieldAccessorTable = new FieldAccessorTable<ReqServList, ReqServList.Builder>(GtReq.internal__static_com_gexin_rp_sdk_dto_ReqServList__Descriptor, new string[]
				{
					"SeqId",
					"Timestamp"
				});
				GtReq.internal__static_com_gexin_rp_sdk_dto_ReqServListResult__Descriptor = GtReq.Descriptor.MessageTypes[3];
				GtReq.internal__static_com_gexin_rp_sdk_dto_ReqServListResult__FieldAccessorTable = new FieldAccessorTable<ReqServListResult, ReqServListResult.Builder>(GtReq.internal__static_com_gexin_rp_sdk_dto_ReqServListResult__Descriptor, new string[]
				{
					"Code",
					"Host",
					"SeqId"
				});
				GtReq.internal__static_com_gexin_rp_sdk_dto_PushListResult__Descriptor = GtReq.Descriptor.MessageTypes[4];
				GtReq.internal__static_com_gexin_rp_sdk_dto_PushListResult__FieldAccessorTable = new FieldAccessorTable<PushListResult, PushListResult.Builder>(GtReq.internal__static_com_gexin_rp_sdk_dto_PushListResult__Descriptor, new string[]
				{
					"Results"
				});
				GtReq.internal__static_com_gexin_rp_sdk_dto_PushResult__Descriptor = GtReq.Descriptor.MessageTypes[5];
				GtReq.internal__static_com_gexin_rp_sdk_dto_PushResult__FieldAccessorTable = new FieldAccessorTable<PushResult, PushResult.Builder>(GtReq.internal__static_com_gexin_rp_sdk_dto_PushResult__Descriptor, new string[]
				{
					"Result",
					"TaskId",
					"MessageId",
					"SeqId",
					"Target",
					"Info",
					"TraceId"
				});
				GtReq.internal__static_com_gexin_rp_sdk_dto_PushOSSingleMessage__Descriptor = GtReq.Descriptor.MessageTypes[6];
				GtReq.internal__static_com_gexin_rp_sdk_dto_PushOSSingleMessage__FieldAccessorTable = new FieldAccessorTable<PushOSSingleMessage, PushOSSingleMessage.Builder>(GtReq.internal__static_com_gexin_rp_sdk_dto_PushOSSingleMessage__Descriptor, new string[]
				{
					"SeqId",
					"Message",
					"Target"
				});
				GtReq.internal__static_com_gexin_rp_sdk_dto_PushMMPSingleMessage__Descriptor = GtReq.Descriptor.MessageTypes[7];
				GtReq.internal__static_com_gexin_rp_sdk_dto_PushMMPSingleMessage__FieldAccessorTable = new FieldAccessorTable<PushMMPSingleMessage, PushMMPSingleMessage.Builder>(GtReq.internal__static_com_gexin_rp_sdk_dto_PushMMPSingleMessage__Descriptor, new string[]
				{
					"SeqId",
					"Message",
					"Target",
					"RequestId"
				});
				GtReq.internal__static_com_gexin_rp_sdk_dto_StartMMPBatchTask__Descriptor = GtReq.Descriptor.MessageTypes[8];
				GtReq.internal__static_com_gexin_rp_sdk_dto_StartMMPBatchTask__FieldAccessorTable = new FieldAccessorTable<StartMMPBatchTask, StartMMPBatchTask.Builder>(GtReq.internal__static_com_gexin_rp_sdk_dto_StartMMPBatchTask__Descriptor, new string[]
				{
					"Message",
					"Expire",
					"SeqId",
					"TaskGroupName"
				});
				GtReq.internal__static_com_gexin_rp_sdk_dto_StartOSBatchTask__Descriptor = GtReq.Descriptor.MessageTypes[9];
				GtReq.internal__static_com_gexin_rp_sdk_dto_StartOSBatchTask__FieldAccessorTable = new FieldAccessorTable<StartOSBatchTask, StartOSBatchTask.Builder>(GtReq.internal__static_com_gexin_rp_sdk_dto_StartOSBatchTask__Descriptor, new string[]
				{
					"Message",
					"Expire"
				});
				GtReq.internal__static_com_gexin_rp_sdk_dto_SingleBatchRequest__Descriptor = GtReq.Descriptor.MessageTypes[10];
				GtReq.internal__static_com_gexin_rp_sdk_dto_SingleBatchRequest__FieldAccessorTable = new FieldAccessorTable<SingleBatchRequest, SingleBatchRequest.Builder>(GtReq.internal__static_com_gexin_rp_sdk_dto_SingleBatchRequest__Descriptor, new string[]
				{
					"BatchId",
					"BatchItem"
				});
				GtReq.internal__static_com_gexin_rp_sdk_dto_SingleBatchItem__Descriptor = GtReq.Descriptor.MessageTypes[11];
				GtReq.internal__static_com_gexin_rp_sdk_dto_SingleBatchItem__FieldAccessorTable = new FieldAccessorTable<SingleBatchItem, SingleBatchItem.Builder>(GtReq.internal__static_com_gexin_rp_sdk_dto_SingleBatchItem__Descriptor, new string[]
				{
					"SeqId",
					"Data"
				});
				GtReq.internal__static_com_gexin_rp_sdk_dto_PushListMessage__Descriptor = GtReq.Descriptor.MessageTypes[12];
				GtReq.internal__static_com_gexin_rp_sdk_dto_PushListMessage__FieldAccessorTable = new FieldAccessorTable<PushListMessage, PushListMessage.Builder>(GtReq.internal__static_com_gexin_rp_sdk_dto_PushListMessage__Descriptor, new string[]
				{
					"SeqId",
					"TaskId",
					"Targets"
				});
				GtReq.internal__static_com_gexin_rp_sdk_dto_EndBatchTask__Descriptor = GtReq.Descriptor.MessageTypes[13];
				GtReq.internal__static_com_gexin_rp_sdk_dto_EndBatchTask__FieldAccessorTable = new FieldAccessorTable<EndBatchTask, EndBatchTask.Builder>(GtReq.internal__static_com_gexin_rp_sdk_dto_EndBatchTask__Descriptor, new string[]
				{
					"TaskId",
					"SeqId"
				});
				GtReq.internal__static_com_gexin_rp_sdk_dto_StopBatchTask__Descriptor = GtReq.Descriptor.MessageTypes[14];
				GtReq.internal__static_com_gexin_rp_sdk_dto_StopBatchTask__FieldAccessorTable = new FieldAccessorTable<StopBatchTask, StopBatchTask.Builder>(GtReq.internal__static_com_gexin_rp_sdk_dto_StopBatchTask__Descriptor, new string[]
				{
					"TaskId",
					"Appkey",
					"AppId",
					"SeqId"
				});
				GtReq.internal__static_com_gexin_rp_sdk_dto_StopBatchTaskResult__Descriptor = GtReq.Descriptor.MessageTypes[15];
				GtReq.internal__static_com_gexin_rp_sdk_dto_StopBatchTaskResult__FieldAccessorTable = new FieldAccessorTable<StopBatchTaskResult, StopBatchTaskResult.Builder>(GtReq.internal__static_com_gexin_rp_sdk_dto_StopBatchTaskResult__Descriptor, new string[]
				{
					"Result",
					"Info",
					"SeqId"
				});
				GtReq.internal__static_com_gexin_rp_sdk_dto_PushMMPAppMessage__Descriptor = GtReq.Descriptor.MessageTypes[16];
				GtReq.internal__static_com_gexin_rp_sdk_dto_PushMMPAppMessage__FieldAccessorTable = new FieldAccessorTable<PushMMPAppMessage, PushMMPAppMessage.Builder>(GtReq.internal__static_com_gexin_rp_sdk_dto_PushMMPAppMessage__Descriptor, new string[]
				{
					"Message",
					"AppIdList",
					"PhoneTypeList",
					"ProvinceList",
					"SeqId"
				});
				GtReq.internal__static_com_gexin_rp_sdk_dto_ServerNotify__Descriptor = GtReq.Descriptor.MessageTypes[17];
				GtReq.internal__static_com_gexin_rp_sdk_dto_ServerNotify__FieldAccessorTable = new FieldAccessorTable<ServerNotify, ServerNotify.Builder>(GtReq.internal__static_com_gexin_rp_sdk_dto_ServerNotify__Descriptor, new string[]
				{
					"Type",
					"Info",
					"Extradata",
					"SeqId"
				});
				GtReq.internal__static_com_gexin_rp_sdk_dto_ServerNotifyResult__Descriptor = GtReq.Descriptor.MessageTypes[18];
				GtReq.internal__static_com_gexin_rp_sdk_dto_ServerNotifyResult__FieldAccessorTable = new FieldAccessorTable<ServerNotifyResult, ServerNotifyResult.Builder>(GtReq.internal__static_com_gexin_rp_sdk_dto_ServerNotifyResult__Descriptor, new string[]
				{
					"SeqId",
					"Info"
				});
				GtReq.internal__static_com_gexin_rp_sdk_dto_OSMessage__Descriptor = GtReq.Descriptor.MessageTypes[19];
				GtReq.internal__static_com_gexin_rp_sdk_dto_OSMessage__FieldAccessorTable = new FieldAccessorTable<OSMessage, OSMessage.Builder>(GtReq.internal__static_com_gexin_rp_sdk_dto_OSMessage__Descriptor, new string[]
				{
					"IsOffline",
					"OfflineExpireTime",
					"Transparent",
					"ExtraData",
					"MsgType",
					"MsgTraceFlag",
					"Priority"
				});
				GtReq.internal__static_com_gexin_rp_sdk_dto_MMPMessage__Descriptor = GtReq.Descriptor.MessageTypes[20];
				GtReq.internal__static_com_gexin_rp_sdk_dto_MMPMessage__FieldAccessorTable = new FieldAccessorTable<MMPMessage, MMPMessage.Builder>(GtReq.internal__static_com_gexin_rp_sdk_dto_MMPMessage__Descriptor, new string[]
				{
					"Transparent",
					"ExtraData",
					"MsgType",
					"MsgTraceFlag",
					"MsgOfflineExpire",
					"IsOffline",
					"Priority",
					"CdnUrl",
					"IsSync"
				});
				GtReq.internal__static_com_gexin_rp_sdk_dto_Transparent__Descriptor = GtReq.Descriptor.MessageTypes[21];
				GtReq.internal__static_com_gexin_rp_sdk_dto_Transparent__FieldAccessorTable = new FieldAccessorTable<Transparent, Transparent.Builder>(GtReq.internal__static_com_gexin_rp_sdk_dto_Transparent__Descriptor, new string[]
				{
					"Id",
					"Action",
					"TaskId",
					"AppKey",
					"AppId",
					"MessageId",
					"PushInfo",
					"ActionChain",
					"Condition",
					"TemplateId",
					"TaskGroupId"
				});
				GtReq.internal__static_com_gexin_rp_sdk_dto_PushInfo__Descriptor = GtReq.Descriptor.MessageTypes[22];
				GtReq.internal__static_com_gexin_rp_sdk_dto_PushInfo__FieldAccessorTable = new FieldAccessorTable<PushInfo, PushInfo.Builder>(GtReq.internal__static_com_gexin_rp_sdk_dto_PushInfo__Descriptor, new string[]
				{
					"Message",
					"ActionKey",
					"Sound",
					"Badge",
					"Payload",
					"LocKey",
					"LocArgs",
					"ActionLocKey",
					"LaunchImage",
					"ContentAvailable",
					"InvalidAPN",
					"ApnJson",
					"InvalidMPN",
					"MpnXml",
					"ValidNotify",
					"NotifyInfo"
				});
				GtReq.internal__static_com_gexin_rp_sdk_dto_NotifyInfo__Descriptor = GtReq.Descriptor.MessageTypes[23];
				GtReq.internal__static_com_gexin_rp_sdk_dto_NotifyInfo__FieldAccessorTable = new FieldAccessorTable<NotifyInfo, NotifyInfo.Builder>(GtReq.internal__static_com_gexin_rp_sdk_dto_NotifyInfo__Descriptor, new string[]
				{
					"Title",
					"Content",
					"Payload",
					"Intent",
					"Url",
					"Type"
				});
				GtReq.internal__static_com_gexin_rp_sdk_dto_ActionChain__Descriptor = GtReq.Descriptor.MessageTypes[24];
				GtReq.internal__static_com_gexin_rp_sdk_dto_ActionChain__FieldAccessorTable = new FieldAccessorTable<ActionChain, ActionChain.Builder>(GtReq.internal__static_com_gexin_rp_sdk_dto_ActionChain__Descriptor, new string[]
				{
					"ActionId",
					"Type",
					"Next",
					"Logo",
					"LogoURL",
					"Title",
					"Text",
					"Clearable",
					"Ring",
					"Buzz",
					"BannerURL",
					"Img",
					"Buttons",
					"Appid",
					"Appstartupid",
					"Autostart",
					"FailedAction",
					"Url",
					"Withcid",
					"IsWithnettype",
					"Address",
					"Content",
					"Ct",
					"Flag",
					"SuccessedAction",
					"UninstalledAction",
					"Name",
					"AutoInstall",
					"WifiAutodownload",
					"ForceDownload",
					"ShowProgress",
					"Post",
					"Headers",
					"Groupable",
					"MmsTitle",
					"MmsURL",
					"Preload",
					"Taskid",
					"Duration",
					"Date",
					"Stype",
					"Field"
				});
				GtReq.internal__static_com_gexin_rp_sdk_dto_InnerFiled__Descriptor = GtReq.Descriptor.MessageTypes[25];
				GtReq.internal__static_com_gexin_rp_sdk_dto_InnerFiled__FieldAccessorTable = new FieldAccessorTable<InnerFiled, InnerFiled.Builder>(GtReq.internal__static_com_gexin_rp_sdk_dto_InnerFiled__Descriptor, new string[]
				{
					"Key",
					"Val",
					"Type"
				});
				GtReq.internal__static_com_gexin_rp_sdk_dto_AppStartUp__Descriptor = GtReq.Descriptor.MessageTypes[26];
				GtReq.internal__static_com_gexin_rp_sdk_dto_AppStartUp__FieldAccessorTable = new FieldAccessorTable<AppStartUp, AppStartUp.Builder>(GtReq.internal__static_com_gexin_rp_sdk_dto_AppStartUp__Descriptor, new string[]
				{
					"Android",
					"Symbia",
					"Ios"
				});
				GtReq.internal__static_com_gexin_rp_sdk_dto_Button__Descriptor = GtReq.Descriptor.MessageTypes[27];
				GtReq.internal__static_com_gexin_rp_sdk_dto_Button__FieldAccessorTable = new FieldAccessorTable<Button, Button.Builder>(GtReq.internal__static_com_gexin_rp_sdk_dto_Button__Descriptor, new string[]
				{
					"Text",
					"Next"
				});
				GtReq.internal__static_com_gexin_rp_sdk_dto_Target__Descriptor = GtReq.Descriptor.MessageTypes[28];
				GtReq.internal__static_com_gexin_rp_sdk_dto_Target__FieldAccessorTable = new FieldAccessorTable<Target, Target.Builder>(GtReq.internal__static_com_gexin_rp_sdk_dto_Target__Descriptor, new string[]
				{
					"AppId",
					"ClientId",
					"Alias"
				});
				return null;
			};
			FileDescriptor.InternalBuildGeneratedFileFrom(descriptorData, new FileDescriptor[0], descriptorAssigner);
		}

		// Token: 0x04000005 RID: 5
		internal static MessageDescriptor internal__static_com_gexin_rp_sdk_dto_GtAuth__Descriptor;

		// Token: 0x04000006 RID: 6
		internal static FieldAccessorTable<GtAuth, GtAuth.Builder> internal__static_com_gexin_rp_sdk_dto_GtAuth__FieldAccessorTable;

		// Token: 0x04000007 RID: 7
		internal static MessageDescriptor internal__static_com_gexin_rp_sdk_dto_GtAuthResult__Descriptor;

		// Token: 0x04000008 RID: 8
		internal static FieldAccessorTable<GtAuthResult, GtAuthResult.Builder> internal__static_com_gexin_rp_sdk_dto_GtAuthResult__FieldAccessorTable;

		// Token: 0x04000009 RID: 9
		internal static MessageDescriptor internal__static_com_gexin_rp_sdk_dto_ReqServList__Descriptor;

		// Token: 0x0400000A RID: 10
		internal static FieldAccessorTable<ReqServList, ReqServList.Builder> internal__static_com_gexin_rp_sdk_dto_ReqServList__FieldAccessorTable;

		// Token: 0x0400000B RID: 11
		internal static MessageDescriptor internal__static_com_gexin_rp_sdk_dto_ReqServListResult__Descriptor;

		// Token: 0x0400000C RID: 12
		internal static FieldAccessorTable<ReqServListResult, ReqServListResult.Builder> internal__static_com_gexin_rp_sdk_dto_ReqServListResult__FieldAccessorTable;

		// Token: 0x0400000D RID: 13
		internal static MessageDescriptor internal__static_com_gexin_rp_sdk_dto_PushListResult__Descriptor;

		// Token: 0x0400000E RID: 14
		internal static FieldAccessorTable<PushListResult, PushListResult.Builder> internal__static_com_gexin_rp_sdk_dto_PushListResult__FieldAccessorTable;

		// Token: 0x0400000F RID: 15
		internal static MessageDescriptor internal__static_com_gexin_rp_sdk_dto_PushResult__Descriptor;

		// Token: 0x04000010 RID: 16
		internal static FieldAccessorTable<PushResult, PushResult.Builder> internal__static_com_gexin_rp_sdk_dto_PushResult__FieldAccessorTable;

		// Token: 0x04000011 RID: 17
		internal static MessageDescriptor internal__static_com_gexin_rp_sdk_dto_PushOSSingleMessage__Descriptor;

		// Token: 0x04000012 RID: 18
		internal static FieldAccessorTable<PushOSSingleMessage, PushOSSingleMessage.Builder> internal__static_com_gexin_rp_sdk_dto_PushOSSingleMessage__FieldAccessorTable;

		// Token: 0x04000013 RID: 19
		internal static MessageDescriptor internal__static_com_gexin_rp_sdk_dto_PushMMPSingleMessage__Descriptor;

		// Token: 0x04000014 RID: 20
		internal static FieldAccessorTable<PushMMPSingleMessage, PushMMPSingleMessage.Builder> internal__static_com_gexin_rp_sdk_dto_PushMMPSingleMessage__FieldAccessorTable;

		// Token: 0x04000015 RID: 21
		internal static MessageDescriptor internal__static_com_gexin_rp_sdk_dto_StartMMPBatchTask__Descriptor;

		// Token: 0x04000016 RID: 22
		internal static FieldAccessorTable<StartMMPBatchTask, StartMMPBatchTask.Builder> internal__static_com_gexin_rp_sdk_dto_StartMMPBatchTask__FieldAccessorTable;

		// Token: 0x04000017 RID: 23
		internal static MessageDescriptor internal__static_com_gexin_rp_sdk_dto_StartOSBatchTask__Descriptor;

		// Token: 0x04000018 RID: 24
		internal static FieldAccessorTable<StartOSBatchTask, StartOSBatchTask.Builder> internal__static_com_gexin_rp_sdk_dto_StartOSBatchTask__FieldAccessorTable;

		// Token: 0x04000019 RID: 25
		internal static MessageDescriptor internal__static_com_gexin_rp_sdk_dto_SingleBatchRequest__Descriptor;

		// Token: 0x0400001A RID: 26
		internal static FieldAccessorTable<SingleBatchRequest, SingleBatchRequest.Builder> internal__static_com_gexin_rp_sdk_dto_SingleBatchRequest__FieldAccessorTable;

		// Token: 0x0400001B RID: 27
		internal static MessageDescriptor internal__static_com_gexin_rp_sdk_dto_SingleBatchItem__Descriptor;

		// Token: 0x0400001C RID: 28
		internal static FieldAccessorTable<SingleBatchItem, SingleBatchItem.Builder> internal__static_com_gexin_rp_sdk_dto_SingleBatchItem__FieldAccessorTable;

		// Token: 0x0400001D RID: 29
		internal static MessageDescriptor internal__static_com_gexin_rp_sdk_dto_PushListMessage__Descriptor;

		// Token: 0x0400001E RID: 30
		internal static FieldAccessorTable<PushListMessage, PushListMessage.Builder> internal__static_com_gexin_rp_sdk_dto_PushListMessage__FieldAccessorTable;

		// Token: 0x0400001F RID: 31
		internal static MessageDescriptor internal__static_com_gexin_rp_sdk_dto_EndBatchTask__Descriptor;

		// Token: 0x04000020 RID: 32
		internal static FieldAccessorTable<EndBatchTask, EndBatchTask.Builder> internal__static_com_gexin_rp_sdk_dto_EndBatchTask__FieldAccessorTable;

		// Token: 0x04000021 RID: 33
		internal static MessageDescriptor internal__static_com_gexin_rp_sdk_dto_StopBatchTask__Descriptor;

		// Token: 0x04000022 RID: 34
		internal static FieldAccessorTable<StopBatchTask, StopBatchTask.Builder> internal__static_com_gexin_rp_sdk_dto_StopBatchTask__FieldAccessorTable;

		// Token: 0x04000023 RID: 35
		internal static MessageDescriptor internal__static_com_gexin_rp_sdk_dto_StopBatchTaskResult__Descriptor;

		// Token: 0x04000024 RID: 36
		internal static FieldAccessorTable<StopBatchTaskResult, StopBatchTaskResult.Builder> internal__static_com_gexin_rp_sdk_dto_StopBatchTaskResult__FieldAccessorTable;

		// Token: 0x04000025 RID: 37
		internal static MessageDescriptor internal__static_com_gexin_rp_sdk_dto_PushMMPAppMessage__Descriptor;

		// Token: 0x04000026 RID: 38
		internal static FieldAccessorTable<PushMMPAppMessage, PushMMPAppMessage.Builder> internal__static_com_gexin_rp_sdk_dto_PushMMPAppMessage__FieldAccessorTable;

		// Token: 0x04000027 RID: 39
		internal static MessageDescriptor internal__static_com_gexin_rp_sdk_dto_ServerNotify__Descriptor;

		// Token: 0x04000028 RID: 40
		internal static FieldAccessorTable<ServerNotify, ServerNotify.Builder> internal__static_com_gexin_rp_sdk_dto_ServerNotify__FieldAccessorTable;

		// Token: 0x04000029 RID: 41
		internal static MessageDescriptor internal__static_com_gexin_rp_sdk_dto_ServerNotifyResult__Descriptor;

		// Token: 0x0400002A RID: 42
		internal static FieldAccessorTable<ServerNotifyResult, ServerNotifyResult.Builder> internal__static_com_gexin_rp_sdk_dto_ServerNotifyResult__FieldAccessorTable;

		// Token: 0x0400002B RID: 43
		internal static MessageDescriptor internal__static_com_gexin_rp_sdk_dto_OSMessage__Descriptor;

		// Token: 0x0400002C RID: 44
		internal static FieldAccessorTable<OSMessage, OSMessage.Builder> internal__static_com_gexin_rp_sdk_dto_OSMessage__FieldAccessorTable;

		// Token: 0x0400002D RID: 45
		internal static MessageDescriptor internal__static_com_gexin_rp_sdk_dto_MMPMessage__Descriptor;

		// Token: 0x0400002E RID: 46
		internal static FieldAccessorTable<MMPMessage, MMPMessage.Builder> internal__static_com_gexin_rp_sdk_dto_MMPMessage__FieldAccessorTable;

		// Token: 0x0400002F RID: 47
		internal static MessageDescriptor internal__static_com_gexin_rp_sdk_dto_Transparent__Descriptor;

		// Token: 0x04000030 RID: 48
		internal static FieldAccessorTable<Transparent, Transparent.Builder> internal__static_com_gexin_rp_sdk_dto_Transparent__FieldAccessorTable;

		// Token: 0x04000031 RID: 49
		internal static MessageDescriptor internal__static_com_gexin_rp_sdk_dto_PushInfo__Descriptor;

		// Token: 0x04000032 RID: 50
		internal static FieldAccessorTable<PushInfo, PushInfo.Builder> internal__static_com_gexin_rp_sdk_dto_PushInfo__FieldAccessorTable;

		// Token: 0x04000033 RID: 51
		internal static MessageDescriptor internal__static_com_gexin_rp_sdk_dto_NotifyInfo__Descriptor;

		// Token: 0x04000034 RID: 52
		internal static FieldAccessorTable<NotifyInfo, NotifyInfo.Builder> internal__static_com_gexin_rp_sdk_dto_NotifyInfo__FieldAccessorTable;

		// Token: 0x04000035 RID: 53
		internal static MessageDescriptor internal__static_com_gexin_rp_sdk_dto_ActionChain__Descriptor;

		// Token: 0x04000036 RID: 54
		internal static FieldAccessorTable<ActionChain, ActionChain.Builder> internal__static_com_gexin_rp_sdk_dto_ActionChain__FieldAccessorTable;

		// Token: 0x04000037 RID: 55
		internal static MessageDescriptor internal__static_com_gexin_rp_sdk_dto_InnerFiled__Descriptor;

		// Token: 0x04000038 RID: 56
		internal static FieldAccessorTable<InnerFiled, InnerFiled.Builder> internal__static_com_gexin_rp_sdk_dto_InnerFiled__FieldAccessorTable;

		// Token: 0x04000039 RID: 57
		internal static MessageDescriptor internal__static_com_gexin_rp_sdk_dto_AppStartUp__Descriptor;

		// Token: 0x0400003A RID: 58
		internal static FieldAccessorTable<AppStartUp, AppStartUp.Builder> internal__static_com_gexin_rp_sdk_dto_AppStartUp__FieldAccessorTable;

		// Token: 0x0400003B RID: 59
		internal static MessageDescriptor internal__static_com_gexin_rp_sdk_dto_Button__Descriptor;

		// Token: 0x0400003C RID: 60
		internal static FieldAccessorTable<Button, Button.Builder> internal__static_com_gexin_rp_sdk_dto_Button__FieldAccessorTable;

		// Token: 0x0400003D RID: 61
		internal static MessageDescriptor internal__static_com_gexin_rp_sdk_dto_Target__Descriptor;

		// Token: 0x0400003E RID: 62
		internal static FieldAccessorTable<Target, Target.Builder> internal__static_com_gexin_rp_sdk_dto_Target__FieldAccessorTable;

		// Token: 0x0400003F RID: 63
		private static FileDescriptor descriptor;
	}
}
