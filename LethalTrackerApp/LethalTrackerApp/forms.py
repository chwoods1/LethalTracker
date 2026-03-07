from django import forms

class HelloForm(forms.Form):
    text_field_1 = forms.CharField(max_length=50)
    text_field_2 = forms.CharField(max_length=100)
    
class StatsForm(forms.Form):
    text_field_1 = forms.CharField(max_length=50)