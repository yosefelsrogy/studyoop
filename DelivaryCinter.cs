using System;
using System.Collections.Generic;
using System.Text;

namespace studyoop
{
    internal class DelivaryCinter
    {
        private Shipment[] arrShip;

        arrShip = new Shipment[10];

            public PositionShip this[int position]
        {
            get
            {
                if (position >= 0 && position < 10)
                    return shipments[position];

                return null;//لو الشرط متحققش
            }
        }

        public PositionTrack this[string code]
        {
            get {
                if (code >= 0 || code < 10)
                {
                    foreach (var x in shipments)//x object of shipment
                    {
                        if(x.TrackingCode ==code)
                        {
                            return x;
                        }
                    }
                    return null;
                }

                }

        }


        public bool AddShipment(Shipment Shipment)
        {
            foreach(var s in shipments)
            {
                if (s == null)
                {
                    s== Shipment;
                    return true;
                }
                return false;
            }
        }

    }
}
