using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using BlazorFizzBuzz.Models;
using BlazorFizzBuzz.Components.Pages;

namespace BlazorFizzBuzz.Components.Validators
{
    public class FizzBuzzValidator : ComponentBase
    {
        private ValidationMessageStore validationMessageStore;

        [CascadingParameter]
        private EditContext CurrentEditContext { get; set; }

        protected override void OnInitialized()
        {
            if (CurrentEditContext == null)
            {
                throw new InvalidOperationException($"{nameof(FizzBuzzValidator)} requires a scascading parameter of type {nameof(EditContext)}. For example, you can use {nameof(FizzBuzzValidator)} inside an {nameof(EditForm)}.");
            }

            validationMessageStore = new(CurrentEditContext);

            // Attach methods to validation events.
            CurrentEditContext.OnFieldChanged += (s, e) => ValidateField(e.FieldIdentifier);
            CurrentEditContext.OnValidationRequested += (s, e) => ValidateAllFields();
        }

        private void ValidateField(FieldIdentifier fieldIdentifier)
        {
            var fizzBuzz = CurrentEditContext.Model as FizzBuzzModel ?? throw new InvalidOperationException($"{nameof(FizzbuzzValidation)} reuires a model of type FizzBuzzModel");

            //Clear previous errors on this field
            validationMessageStore.Clear(fieldIdentifier);

            //validate the field
            if(fieldIdentifier.FieldName == nameof(FizzBuzzModel.FizzValue))
            {
                if(fizzBuzz.FizzValue >= fizzBuzz.BuzzValue)
                {
                    validationMessageStore.Add(fieldIdentifier, "The Fizz value must be less than the Buzz value");
                }
            }
            else if(fieldIdentifier.FieldName == nameof(FizzBuzzModel.BuzzValue))
            {
                if(fizzBuzz.BuzzValue <= fizzBuzz.FizzValue)
                {
                    validationMessageStore.Add(fieldIdentifier, "The Buzz value must be greater than the Fizz value");
                }
            }
            else if(fieldIdentifier.FieldName == nameof(FizzBuzzModel.StopValue))
            {
                int requiredStopValue = fizzBuzz.FizzValue * fizzBuzz.BuzzValue;
                if (fizzBuzz.StopValue < requiredStopValue)
                {
                    validationMessageStore.Add(fieldIdentifier, $"The Stop value must be greater than or equal to the {requiredStopValue}");
                }
            }
        }
        private void ValidateAllFields()
        {
            var fizzBuzz = CurrentEditContext.Model as FizzBuzzModel ?? throw new InvalidOperationException($"{nameof(FizzbuzzValidation)} reuires a model of type FizzBuzzModel");

            //Clear all Validation messages
            validationMessageStore.Clear();
            ValidateField(new FieldIdentifier(fizzBuzz, nameof(FizzBuzzModel.FizzValue)));
            ValidateField(new FieldIdentifier(fizzBuzz, nameof(FizzBuzzModel.BuzzValue)));
            ValidateField(new FieldIdentifier(fizzBuzz, nameof(FizzBuzzModel.StopValue)));
            //Notity the edit context of validation state changes
            CurrentEditContext.NotifyValidationStateChanged();
        }
    }
}
