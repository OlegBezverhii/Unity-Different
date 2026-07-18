using System;
using System.Xml.Serialization;

namespace UnityDiff.UnityFiles
{
	// Token: 0x02000027 RID: 39
	public class InstanceElementDesc
	{
		// Token: 0x1700005E RID: 94
		// (get) Token: 0x0600010C RID: 268 RVA: 0x00004568 File Offset: 0x00002768
		// (set) Token: 0x0600010B RID: 267 RVA: 0x0000455F File Offset: 0x0000275F
		[XmlAttribute]
		public string name { get; set; }

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600010E RID: 270 RVA: 0x00004579 File Offset: 0x00002779
		// (set) Token: 0x0600010D RID: 269 RVA: 0x00004570 File Offset: 0x00002770
		[XmlElement("value")]
		public string Value { get; set; }

		[XmlElement("instanceElementDesc")]
		public System.Collections.Generic.List<InstanceElementDesc> Children { get; set; }
	}
}
