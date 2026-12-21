using DataManager;
using System.ComponentModel;
using UserInterface.Commands;

namespace UserInterface.Popups.ViewModels
{
    public class QuestionPopupVM : ViewModelBase, IDataErrorInfo
    {
        private Sheet underlyingClass;

        private string questionCountText;

        public string QuestionCountText
        {
            get => questionCountText;
            set
            {
                questionCountText = value;
                OnPropertyChanged(this, nameof(QuestionCountText));
                OnPropertyChanged(this, nameof(IsValid));
                IncrementCommand.OnCanExecuteChanged(this, EventArgs.Empty);
                DecrementCommand.OnCanExecuteChanged(this, EventArgs.Empty);
            }
        }

        /// <summary>
        /// The entered number of questions, or null if the text is not a whole number of at least zero.
        /// </summary>
        public int? QuestionCount => int.TryParse(questionCountText, out int count) && count >= 0 ? count : null;

        public bool IsValid => QuestionCount is not null;

        public string Error => "";

        public string this[string propertyName] =>
            propertyName == nameof(QuestionCountText) && !IsValid ? "Enter a whole number, 0 or more" : "";

        public DataCommands.ChangeQuestionCount IncrementCommand { get; }
        public DataCommands.ChangeQuestionCount DecrementCommand { get; }

        public QuestionPopupVM(Sheet underlyingClass)
        {
            this.underlyingClass = underlyingClass;
            questionCountText = underlyingClass.List.Count.ToString();
            IncrementCommand = new DataCommands.ChangeQuestionCount(this, 1);
            DecrementCommand = new DataCommands.ChangeQuestionCount(this, -1);
        }

        public void Apply()
        {
            if (QuestionCount is int count) AddOrRemoveQuestions(count);
        }

        public void AddOrRemoveQuestions(int newCount)
        {
            while (newCount > underlyingClass.List.Count)
            {
                underlyingClass.List.Add(new Question($"Q{underlyingClass.List.Count + 1}")); // Add questions until there is enough
            }

            while (newCount < underlyingClass.List.Count)
            {
                underlyingClass.List.RemoveAt(underlyingClass.List.Count - 1); // Or remove the last question until there is the right amount
            }
        }
    }
}
