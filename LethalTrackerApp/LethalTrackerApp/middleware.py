from django.shortcuts import redirect

class FourTwoNineMiddleware:
    def __init__(self, get_response):
        self.get_response = get_response

    def __call__(self, request):
        response = self.get_response(request)
        if response.status_code == 429:
            return redirect('429')
        return response

    