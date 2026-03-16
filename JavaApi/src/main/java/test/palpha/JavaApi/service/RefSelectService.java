package test.palpha.JavaApi.service;

import test.palpha.JavaApi.request.RefLoadFormDto;
import test.palpha.JavaApi.response.LoadOutDto;

public interface RefSelectService {

    LoadOutDto load(RefLoadFormDto form);
}
