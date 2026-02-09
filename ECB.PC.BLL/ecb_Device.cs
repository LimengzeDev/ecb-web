using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x02000013 RID: 19
	public class ecb_Device
	{
		// Token: 0x060000EB RID: 235 RVA: 0x0000FE54 File Offset: 0x0000E054
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_Device");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060000EC RID: 236 RVA: 0x0000FEB8 File Offset: 0x0000E0B8
		public bool Add(ecb_Device model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_Device(");
			stringBuilder.Append("ID,ColumnId,ColumnPath,DeviceNo,DeviceName,Place,CreateDate,CreateUserId)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@ColumnId,@ColumnPath,@DeviceNo,@DeviceName,@Place,@CreateDate,@CreateUserId)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@DeviceNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@DeviceName", SqlDbType.NVarChar, 50),
				new SqlParameter("@Place", SqlDbType.NVarChar, 255),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.DeviceNo;
			array[4].Value = model.DeviceName;
			array[5].Value = model.Place;
			array[6].Value = model.CreateDate;
			array[7].Value = model.CreateUserId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000ED RID: 237 RVA: 0x0001003C File Offset: 0x0000E23C
		public bool Update(ecb_Device model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_Device set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("DeviceNo=@DeviceNo,");
			stringBuilder.Append("DeviceName=@DeviceName,");
			stringBuilder.Append("Place=@Place,");
			stringBuilder.Append("CreateDate=@CreateDate,");
			stringBuilder.Append("CreateUserId=@CreateUserId");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@DeviceNo", SqlDbType.NVarChar, 50),
				new SqlParameter("@DeviceName", SqlDbType.NVarChar, 50),
				new SqlParameter("@Place", SqlDbType.NVarChar, 255),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.DeviceNo;
			array[3].Value = model.DeviceName;
			array[4].Value = model.Place;
			array[5].Value = model.CreateDate;
			array[6].Value = model.CreateUserId;
			array[7].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000EE RID: 238 RVA: 0x000101FC File Offset: 0x0000E3FC
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_Device ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00010274 File Offset: 0x0000E474
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_Device ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x000102CC File Offset: 0x0000E4CC
		public ecb_Device GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,ColumnId,ColumnPath,DeviceNo,DeviceName,Place,CreateDate,CreateUserId from ecb_Device ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			ecb_Device ecb_Device = new ecb_Device();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_Device result;
			if (flag)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x0001037C File Offset: 0x0000E57C
		public ecb_Device DataRowToModel(DataRow row)
		{
			ecb_Device ecb_Device = new ecb_Device();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["ID"] != null && row["ID"].ToString() != "";
				if (flag2)
				{
					ecb_Device.ID = new Guid(row["ID"].ToString());
				}
				bool flag3 = row["ColumnId"] != null && row["ColumnId"].ToString() != "";
				if (flag3)
				{
					ecb_Device.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				bool flag4 = row["ColumnPath"] != null;
				if (flag4)
				{
					ecb_Device.ColumnPath = row["ColumnPath"].ToString();
				}
				bool flag5 = row["DeviceNo"] != null;
				if (flag5)
				{
					ecb_Device.DeviceNo = row["DeviceNo"].ToString();
				}
				bool flag6 = row["DeviceName"] != null;
				if (flag6)
				{
					ecb_Device.DeviceName = row["DeviceName"].ToString();
				}
				bool flag7 = row["Place"] != null;
				if (flag7)
				{
					ecb_Device.Place = row["Place"].ToString();
				}
				bool flag8 = row["CreateDate"] != null && row["CreateDate"].ToString() != "";
				if (flag8)
				{
					ecb_Device.CreateDate = DateTime.Parse(row["CreateDate"].ToString());
				}
				bool flag9 = row["CreateUserId"] != null && row["CreateUserId"].ToString() != "";
				if (flag9)
				{
					ecb_Device.CreateUserId = new Guid(row["CreateUserId"].ToString());
				}
			}
			return ecb_Device;
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x0001058C File Offset: 0x0000E78C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,ColumnId,ColumnPath,DeviceNo,DeviceName,Place,CreateDate,CreateUserId ");
			stringBuilder.Append(" FROM ecb_Device ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x000105F0 File Offset: 0x0000E7F0
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,ColumnId,ColumnPath,DeviceNo,DeviceName,Place,CreateDate,CreateUserId ");
			stringBuilder.Append(" FROM ecb_Device ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00010694 File Offset: 0x0000E894
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_Device ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			bool flag2 = single == null;
			int result;
			if (flag2)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00010704 File Offset: 0x0000E904
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			bool flag = !string.IsNullOrEmpty(orderby.Trim());
			if (flag)
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.ID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ecb_Device T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
