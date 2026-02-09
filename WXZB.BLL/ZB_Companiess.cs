using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using WXZB.Model;
using YunEdu.DBUtility;

namespace WXZB.BLL
{
	// Token: 0x02000005 RID: 5
	public class ZB_Companiess
	{
		// Token: 0x06000030 RID: 48 RVA: 0x00004AF0 File Offset: 0x00002CF0
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ZB_Companiess");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00004B58 File Offset: 0x00002D58
		public bool Add(ZB_Companiess model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ZB_Companiess(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,UserId,UserName,Name,CorporateRepresentative,OrgCode,OrgCodeImg,BusinessLicenceImg,ContactPhone,Address,ContactUserCName,MobilePhone,CreateTime,IsChecked,IsPassed,CheckUserId,CheckTime,Comments,ThreeInOneImg,RegAddress)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@UserId,@UserName,@Name,@CorporateRepresentative,@OrgCode,@OrgCodeImg,@BusinessLicenceImg,@ContactPhone,@Address,@ContactUserCName,@MobilePhone,@CreateTime,@IsChecked,@IsPassed,@CheckUserId,@CheckTime,@Comments,@ThreeInOneImg,@RegAddress)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserName", SqlDbType.NVarChar, 25),
				new SqlParameter("@Name", SqlDbType.NVarChar, 250),
				new SqlParameter("@CorporateRepresentative", SqlDbType.NVarChar, 50),
				new SqlParameter("@OrgCode", SqlDbType.NVarChar, 20),
				new SqlParameter("@OrgCodeImg", SqlDbType.NVarChar, 255),
				new SqlParameter("@BusinessLicenceImg", SqlDbType.NVarChar, 255),
				new SqlParameter("@ContactPhone", SqlDbType.NVarChar, 16),
				new SqlParameter("@Address", SqlDbType.NVarChar, 255),
				new SqlParameter("@ContactUserCName", SqlDbType.NVarChar, 50),
				new SqlParameter("@MobilePhone", SqlDbType.NVarChar, 11),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@IsChecked", SqlDbType.Bit, 1),
				new SqlParameter("@IsPassed", SqlDbType.Bit, 1),
				new SqlParameter("@CheckUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CheckTime", SqlDbType.DateTime),
				new SqlParameter("@Comments", SqlDbType.NVarChar, 250),
				new SqlParameter("@ThreeInOneImg", SqlDbType.NVarChar, 255),
				new SqlParameter("@RegAddress", SqlDbType.Int)
			};
			array[0].Value = model.Id;
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.UserId;
			array[4].Value = model.UserName;
			array[5].Value = model.Name;
			array[6].Value = model.CorporateRepresentative;
			array[7].Value = model.OrgCode;
			array[8].Value = model.OrgCodeImg;
			array[9].Value = model.BusinessLicenceImg;
			array[10].Value = model.ContactPhone;
			array[11].Value = model.Address;
			array[12].Value = model.ContactUserCName;
			array[13].Value = model.MobilePhone;
			array[14].Value = model.CreateTime;
			array[15].Value = model.IsChecked;
			array[16].Value = model.IsPassed;
			array[17].Value = model.CheckUserId;
			array[18].Value = model.CheckTime;
			array[19].Value = model.Comments;
			array[20].Value = model.ThreeInOneImg;
			array[21].Value = model.RegAddress;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00004EF0 File Offset: 0x000030F0
		public bool Update(ZB_Companiess model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ZB_Companiess set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("UserId=@UserId,");
			stringBuilder.Append("UserName=@UserName,");
			stringBuilder.Append("Name=@Name,");
			stringBuilder.Append("CorporateRepresentative=@CorporateRepresentative,");
			stringBuilder.Append("OrgCode=@OrgCode,");
			stringBuilder.Append("OrgCodeImg=@OrgCodeImg,");
			stringBuilder.Append("BusinessLicenceImg=@BusinessLicenceImg,");
			stringBuilder.Append("ContactPhone=@ContactPhone,");
			stringBuilder.Append("Address=@Address,");
			stringBuilder.Append("ContactUserCName=@ContactUserCName,");
			stringBuilder.Append("MobilePhone=@MobilePhone,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("IsChecked=@IsChecked,");
			stringBuilder.Append("IsPassed=@IsPassed,");
			stringBuilder.Append("CheckUserId=@CheckUserId,");
			stringBuilder.Append("CheckTime=@CheckTime,");
			stringBuilder.Append("Comments=@Comments,");
			stringBuilder.Append("ThreeInOneImg=@ThreeInOneImg,");
			stringBuilder.Append("RegAddress=@RegAddress");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserName", SqlDbType.NVarChar, 25),
				new SqlParameter("@Name", SqlDbType.NVarChar, 250),
				new SqlParameter("@CorporateRepresentative", SqlDbType.NVarChar, 50),
				new SqlParameter("@OrgCode", SqlDbType.NVarChar, 20),
				new SqlParameter("@OrgCodeImg", SqlDbType.NVarChar, 255),
				new SqlParameter("@BusinessLicenceImg", SqlDbType.NVarChar, 255),
				new SqlParameter("@ContactPhone", SqlDbType.NVarChar, 16),
				new SqlParameter("@Address", SqlDbType.NVarChar, 255),
				new SqlParameter("@ContactUserCName", SqlDbType.NVarChar, 50),
				new SqlParameter("@MobilePhone", SqlDbType.NVarChar, 11),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@IsChecked", SqlDbType.Bit, 1),
				new SqlParameter("@IsPassed", SqlDbType.Bit, 1),
				new SqlParameter("@CheckUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CheckTime", SqlDbType.DateTime),
				new SqlParameter("@Comments", SqlDbType.NVarChar, 250),
				new SqlParameter("@ThreeInOneImg", SqlDbType.NVarChar, 255),
				new SqlParameter("@RegAddress", SqlDbType.Int),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.UserId;
			array[3].Value = model.UserName;
			array[4].Value = model.Name;
			array[5].Value = model.CorporateRepresentative;
			array[6].Value = model.OrgCode;
			array[7].Value = model.OrgCodeImg;
			array[8].Value = model.BusinessLicenceImg;
			array[9].Value = model.ContactPhone;
			array[10].Value = model.Address;
			array[11].Value = model.ContactUserCName;
			array[12].Value = model.MobilePhone;
			array[13].Value = model.CreateTime;
			array[14].Value = model.IsChecked;
			array[15].Value = model.IsPassed;
			array[16].Value = model.CheckUserId;
			array[17].Value = model.CheckTime;
			array[18].Value = model.Comments;
			array[19].Value = model.ThreeInOneImg;
			array[20].Value = model.RegAddress;
			array[21].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000033 RID: 51 RVA: 0x0000536C File Offset: 0x0000356C
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ZB_Companiess ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000034 RID: 52 RVA: 0x000053EC File Offset: 0x000035EC
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ZB_Companiess ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00005448 File Offset: 0x00003648
		public ZB_Companiess GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from ZB_Companiess ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ZB_Companiess zb_Companiess = new ZB_Companiess();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ZB_Companiess result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00005500 File Offset: 0x00003700
		public ZB_Companiess DataRowToModel(DataRow row)
		{
			ZB_Companiess zb_Companiess = new ZB_Companiess();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					zb_Companiess.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					zb_Companiess.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					zb_Companiess.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["UserId"] != null && row["UserId"].ToString() != "")
				{
					zb_Companiess.UserId = new Guid(row["UserId"].ToString());
				}
				if (row["UserName"] != null)
				{
					zb_Companiess.UserName = row["UserName"].ToString();
				}
				if (row["Name"] != null)
				{
					zb_Companiess.Name = row["Name"].ToString();
				}
				if (row["CorporateRepresentative"] != null)
				{
					zb_Companiess.CorporateRepresentative = row["CorporateRepresentative"].ToString();
				}
				if (row["OrgCode"] != null)
				{
					zb_Companiess.OrgCode = row["OrgCode"].ToString();
				}
				if (row["OrgCodeImg"] != null)
				{
					zb_Companiess.OrgCodeImg = row["OrgCodeImg"].ToString();
				}
				if (row["BusinessLicenceImg"] != null)
				{
					zb_Companiess.BusinessLicenceImg = row["BusinessLicenceImg"].ToString();
				}
				if (row["ContactPhone"] != null)
				{
					zb_Companiess.ContactPhone = row["ContactPhone"].ToString();
				}
				if (row["Address"] != null)
				{
					zb_Companiess.Address = row["Address"].ToString();
				}
				if (row["ContactUserCName"] != null)
				{
					zb_Companiess.ContactUserCName = row["ContactUserCName"].ToString();
				}
				if (row["MobilePhone"] != null)
				{
					zb_Companiess.MobilePhone = row["MobilePhone"].ToString();
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					zb_Companiess.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["IsChecked"] != null && row["IsChecked"].ToString() != "")
				{
					if (row["IsChecked"].ToString() == "1" || row["IsChecked"].ToString().ToLower() == "true")
					{
						zb_Companiess.IsChecked = true;
					}
					else
					{
						zb_Companiess.IsChecked = false;
					}
				}
				if (row["IsPassed"] != null && row["IsPassed"].ToString() != "")
				{
					if (row["IsPassed"].ToString() == "1" || row["IsPassed"].ToString().ToLower() == "true")
					{
						zb_Companiess.IsPassed = true;
					}
					else
					{
						zb_Companiess.IsPassed = false;
					}
				}
				if (row["CheckUserId"] != null && row["CheckUserId"].ToString() != "")
				{
					zb_Companiess.CheckUserId = new Guid(row["CheckUserId"].ToString());
				}
				if (row["CheckTime"] != null && row["CheckTime"].ToString() != "")
				{
					zb_Companiess.CheckTime = new DateTime?(DateTime.Parse(row["CheckTime"].ToString()));
				}
				if (row["Comments"] != null)
				{
					zb_Companiess.Comments = row["Comments"].ToString();
				}
				if (row["ThreeInOneImg"] != null)
				{
					zb_Companiess.ThreeInOneImg = row["ThreeInOneImg"].ToString();
				}
				if (row["RegAddress"] != null && row["RegAddress"].ToString() != "")
				{
					zb_Companiess.RegAddress = int.Parse(row["RegAddress"].ToString());
				}
			}
			return zb_Companiess;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00005AB0 File Offset: 0x00003CB0
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM ZB_Companiess ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00005B18 File Offset: 0x00003D18
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM ZB_Companiess ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00005BC4 File Offset: 0x00003DC4
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ZB_Companiess ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			int result;
			if (single == null)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00005C38 File Offset: 0x00003E38
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			if (!string.IsNullOrEmpty(orderby.Trim()))
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ZB_Companiess T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00005CFC File Offset: 0x00003EFC
		public ZB_Companiess GetModelByUserId(Guid UserId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 * from ZB_Companiess ");
			stringBuilder.Append(" where UserId=@UserId ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = UserId;
			ZB_Companiess zb_Companiess = new ZB_Companiess();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ZB_Companiess result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}
	}
}
