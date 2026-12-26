using System;

public sealed class Reservation
{
    public string Student { get; }
    public string Course { get; }
    public string Email { get; }
    public string Phone { get; }
    public bool Mail { get; }
    public bool Sms { get; }
    public bool Priority { get; }

    private Reservation(
        string student,
        string course,
        string email,
        string phone,
        bool mail,
        bool sms,
        bool priority)
    {
        Student = student.Trim();
        Course = course.Trim();
        Email = email?.Trim();
        Phone = phone?.Trim();

        Mail = mail;
        Sms = sms;
        Priority = priority;
    }

    public sealed class Builder
    {
        private readonly string student;
        private readonly string course;

        private string email;
        private string phone;

        private bool mail;
        private bool sms;
        private bool priority;

        public Builder(string student, string course)
        {
            this.student = student;
            this.course = course;
        }

        public Builder Email(string emailAddress)
        {
            email = emailAddress;
            return this;
        }

        public Builder Phone(string phoneNumber)
        {
            phone = phoneNumber;
            return this;
        }

        public Builder EmailEnabled(bool enabled)
        {
            mail = enabled;
            return this;
        }

        public Builder SmsEnabled(bool enabled)
        {
            sms = enabled;
            return this;
        }

        public Builder Priority(bool enabled)
        {
            priority = enabled;
            return this;
        }

        public Reservation Build()
        {
            if (string.IsNullOrWhiteSpace(student))
                throw new ArgumentException(
                    "Studenti është i detyrueshëm.");

            if (string.IsNullOrWhiteSpace(course))
                throw new ArgumentException(
                    "Kursi është i detyrueshëm.");

            if (mail && string.IsNullOrWhiteSpace(email))
                throw new ArgumentException(
                    "Email është i detyrueshëm kur Mail është aktiv.");

            if (sms && string.IsNullOrWhiteSpace(phone))
                throw new ArgumentException(
                    "Telefoni është i detyrueshëm kur SMS është aktiv.");

            if (!mail && !sms)
                throw new ArgumentException(
                    "Duhet të aktivizohet të paktën një kanal komunikimi.");

            return new Reservation(
                student,
                course,
                email,
                phone,
                mail,
                sms,
                priority
            );
        }
    }
}
