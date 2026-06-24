using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.Model.Common
{
    public class RegionInfo
    {

        public string status { get; set; }

        public string info { get; set; }


        public string infocode { get; set; }


        public RegionDetail regeocode { get; set; }

    }

    public class RegionDetail
    {

        public string formatted_address { get; set; }

        public RegionDetailInfo addressComponent { get; set; }
    }

    public class RegionDetailInfo
    {

        public dynamic city { get; set; }

        public string province { get; set; }

        public string adcode { get; set; }


        public string district { get; set; }


        public string towncode { get; set; }


        public string township { get; set; }

        public dynamic businessAreas { get; set; }


        public dynamic building { get; set; }


        public dynamic neighborhood { get; set; }

        public string citycode { get; set; }

    }

    public class neighborhood
    {
        public string name { get; set; }

        public string type { get; set; }

    }
}
