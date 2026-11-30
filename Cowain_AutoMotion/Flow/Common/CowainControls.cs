using System;

namespace Cowain_UI
{
    /// <summary>
    /// DateTimePicker with the small EditValue/Properties surface used by the legacy screens.
    /// </summary>
    public class DateTimePickerEx : System.Windows.Forms.DateTimePicker
    {
        private readonly DateProperties properties;

        public DateTimePickerEx()
        {
            this.properties = new DateProperties(this);
            this.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.CustomFormat = "yyyy/MM/dd HH:mm";
        }

        public object EditValue
        {
            get { return this.Value; }
            set
            {
                if (value == null)
                {
                    return;
                }
                if (value is DateTime)
                {
                    this.Value = (DateTime)value;
                    return;
                }
                DateTime parsed;
                if (DateTime.TryParse(value.ToString(), out parsed))
                {
                    this.Value = parsed;
                }
            }
        }

        public DateProperties Properties
        {
            get { return properties; }
        }

        public class DateProperties
        {
            private readonly DateTimePickerEx owner;

            internal DateProperties(DateTimePickerEx owner)
            {
                this.owner = owner;
            }

            public DateTime MinValue
            {
                get { return owner.MinDate; }
                set { owner.MinDate = value; }
            }

            public DateTime MaxValue
            {
                get { return owner.MaxDate; }
                set { owner.MaxDate = value; }
            }
        }
    }
}
