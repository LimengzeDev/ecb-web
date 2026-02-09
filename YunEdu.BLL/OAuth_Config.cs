using System;
using System.Collections.Generic;
using System.Data;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.DALFactory;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.BLL
{
	// Token: 0x02000055 RID: 85
	public class OAuth_Config
	{
		// Token: 0x060005A3 RID: 1443 RVA: 0x00014740 File Offset: 0x00013740
		public bool Exists(Guid ConfigID)
		{
			return this.dal.Exists(ConfigID);
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x00014760 File Offset: 0x00013760
		public bool Add(OAuth_Config model)
		{
			return this.dal.Add(model);
		}

		// Token: 0x060005A5 RID: 1445 RVA: 0x00014780 File Offset: 0x00013780
		public bool Update(OAuth_Config model)
		{
			return this.dal.Update(model);
		}

		// Token: 0x060005A6 RID: 1446 RVA: 0x000147A0 File Offset: 0x000137A0
		public bool Delete(Guid ConfigID)
		{
			return this.dal.Delete(ConfigID);
		}

		// Token: 0x060005A7 RID: 1447 RVA: 0x000147C0 File Offset: 0x000137C0
		public bool DeleteList(string ConfigIDlist)
		{
			return this.dal.DeleteList(ConfigIDlist);
		}

		// Token: 0x060005A8 RID: 1448 RVA: 0x000147E0 File Offset: 0x000137E0
		public OAuth_Config GetModel(Guid ConfigID)
		{
			return this.dal.GetModel(ConfigID);
		}

		// Token: 0x060005A9 RID: 1449 RVA: 0x00014800 File Offset: 0x00013800
		public OAuth_Config GetModelByCache(Guid ConfigID)
		{
			string cacheKey = "OAuth_ConfigModel-" + ConfigID;
			object obj = YunEdu.Common.DataCache.GetCache(cacheKey);
			if (obj == null)
			{
				try
				{
					obj = this.dal.GetModel(ConfigID);
					if (obj != null)
					{
						int configInt = ConfigHelper.GetConfigInt("ModelCache");
						YunEdu.Common.DataCache.SetCache(cacheKey, obj, DateTime.Now.AddMinutes((double)configInt), TimeSpan.Zero);
					}
				}
				catch
				{
				}
			}
			return (OAuth_Config)obj;
		}

		// Token: 0x060005AA RID: 1450 RVA: 0x0001489C File Offset: 0x0001389C
		public DataSet GetList(string strWhere)
		{
			return this.dal.GetList(strWhere);
		}

		// Token: 0x060005AB RID: 1451 RVA: 0x000148BC File Offset: 0x000138BC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			return this.dal.GetList(Top, strWhere, filedOrder);
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x000148DC File Offset: 0x000138DC
		public List<OAuth_Config> GetModelList(string strWhere)
		{
			DataSet list = this.dal.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060005AD RID: 1453 RVA: 0x00014910 File Offset: 0x00013910
		public List<OAuth_Config> DataTableToList(DataTable dt)
		{
			List<OAuth_Config> list = new List<OAuth_Config>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					OAuth_Config oauth_Config = this.dal.DataRowToModel(dt.Rows[i]);
					if (oauth_Config != null)
					{
						list.Add(oauth_Config);
					}
				}
			}
			return list;
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x00014988 File Offset: 0x00013988
		public DataSet GetAllList()
		{
			return this.GetList("");
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x000149A8 File Offset: 0x000139A8
		public int GetRecordCount(string strWhere)
		{
			return this.dal.GetRecordCount(strWhere);
		}

		// Token: 0x060005B0 RID: 1456 RVA: 0x000149C8 File Offset: 0x000139C8
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			return this.dal.GetListByPage(strWhere, orderby, startIndex, endIndex);
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x000149EC File Offset: 0x000139EC
		public static OAuth_Config GetConfig(string ptid)
		{
			OAuth_Config oauth_Config = new OAuth_Config();
			IList<OAuth_Config> modelList = oauth_Config.GetModelList("JC_ID='" + ptid + "'");
			return (modelList.Count > 0) ? modelList[0] : null;
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x00014A30 File Offset: 0x00013A30
		public string GetJc_ConfigName(string oauth_config_id)
		{
			string result = "-";
			JC_Config jc_Config = new JC_Config();
			if (DataSecurity.IsGuid(oauth_config_id))
			{
				OAuth_Config model = this.GetModel(new Guid(oauth_config_id));
				if (model != null)
				{
					JC_Config model2 = jc_Config.GetModel(model.JC_ID);
					if (model2 != null)
					{
						result = model2.SystemName;
					}
				}
			}
			return result;
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x00014A9C File Offset: 0x00013A9C
		public string GetJc_ConfigArea(string oauth_config_id)
		{
			string result = "-";
			JC_Config jc_Config = new JC_Config();
			if (DataSecurity.IsGuid(oauth_config_id))
			{
				OAuth_Config model = this.GetModel(new Guid(oauth_config_id));
				if (model != null)
				{
					JC_Config model2 = jc_Config.GetModel(model.JC_ID);
					if (model2 != null)
					{
						result = new BM_Areas().GetModel(model2.AreaId).AreaName;
					}
				}
			}
			return result;
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x00014B18 File Offset: 0x00013B18
		public string GetJc_ConfigUrl(string oauth_config_id)
		{
			string result = "-";
			JC_Config jc_Config = new JC_Config();
			if (DataSecurity.IsGuid(oauth_config_id))
			{
				OAuth_Config model = this.GetModel(new Guid(oauth_config_id));
				if (model != null)
				{
					JC_Config model2 = jc_Config.GetModel(model.JC_ID);
					if (model2 != null)
					{
						result = DESEncrypt.Decrypt(model2.DomainName, "Xue@Yun%66");
					}
				}
			}
			return result;
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x00014B90 File Offset: 0x00013B90
		public OAuth_Config GetModelBySiteConfigId(Guid configId)
		{
			return this.dal.GetModelBySiteConfigId(configId);
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x00014BB0 File Offset: 0x00013BB0
		public OAuth_Config GetModelByDomain(string domian)
		{
			string strWhere = "SSOServicePath like 'http://" + domian + "%'";
			DataSet list = this.GetList(strWhere);
			OAuth_Config result;
			if (list.Tables[0].Rows.Count > 0)
			{
				result = this.dal.DataRowToModel(list.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x04000054 RID: 84
		private readonly IOAuth_Config dal = DataAccess.CreateOAuth_Config();
	}
}
